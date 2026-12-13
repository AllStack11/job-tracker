using System.Globalization;
using System.Security.Cryptography;
using Docker.DotNet;
using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;

namespace JobTracker.IntegrationTests;

/// <summary>Owns one local PostgreSQL server and its disposable data for a database test.</summary>
/// <remarks>Always dispose the fixture. Unexpected startup and cleanup failures are reported without provider output.</remarks>
internal sealed class PostgresFixture : IAsyncDisposable
{
    private const string Image = "docker.io/library/postgres:18.7-alpine3.25@sha256:160c9d77c84f677c94b26bd4756374f9e5a482a2d225b727776e4d8ad864bf58";
    private const ushort PostgresPort = 5432;
    private const string Loopback = "127.0.0.1";
    private const string Database = "jt008";
    private static readonly TimeSpan StartupLimit = TimeSpan.FromMinutes(2);

    private readonly DockerClient docker;
    private readonly NpgsqlConnectionStringBuilder settings;
    private IContainer? container;

    private PostgresFixture(DockerClient docker, string name, string password)
    {
        this.docker = docker;
        Name = name;
        settings = new NpgsqlConnectionStringBuilder
        {
            Host = Loopback,
            Username = Database,
            Database = Database,
            Password = password,
            Pooling = false,
            Timeout = 3,
            CommandTimeout = 5,
            SslMode = SslMode.Disable,
        };
    }

    internal string Name { get; }

    internal int Port => settings.Port;

    /// <summary>Starts a disposable server and verifies its actual TCP binding and authenticated readiness.</summary>
    internal static async Task<PostgresFixture> StartAsync(CancellationToken cancellationToken)
    {
        var endpoint = LocalDockerEndpoint();
        var docker = CreateDockerClient(endpoint);
        using var startup = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        startup.CancelAfter(StartupLimit);
        await VerifyLocalEngineAsync(docker, startup.Token);

        var fixture = new PostgresFixture(docker, $"jt008-postgres-{Guid.NewGuid():N}",
            Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
        try
        {
            await fixture.StartContainerAsync(endpoint, startup.Token);
            return fixture;
        }
        catch
        {
            // Startup can fail after Docker accepts creation but before Testcontainers reads the container ID.
            await fixture.DisposeAsync();
            throw;
        }
    }

    /// <summary>Creates an unopened connection with no pooling. The caller owns disposal.</summary>
    internal NpgsqlConnection CreateConnection(bool useWrongPassword = false)
    {
        var connection = new NpgsqlConnectionStringBuilder(settings.ConnectionString);
        if (useWrongPassword)
            connection.Password = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        return new NpgsqlConnection(connection.ConnectionString);
    }

    /// <summary>Removes only the container and anonymous volumes owned by this fixture.</summary>
    public async ValueTask DisposeAsync()
    {
        try
        {
            if (container is not null)
            {
                try
                {
                    await container.DisposeAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(10));
                }
                catch (Exception)
                {
                    // The bounded removal by unique name below is the fallback.
                }
            }

            using var cleanup = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            await docker.Containers.RemoveContainerAsync(
                Name, new ContainerRemoveParameters { Force = true, RemoveVolumes = true }, cleanup.Token);
        }
        catch (DockerContainerNotFoundException)
        {
            // Creation can fail before Docker allocates any resource.
        }
        catch (Exception)
        {
            throw new InvalidOperationException($"PostgreSQL cleanup failed for {Name}. Inspect that container locally.");
        }
        finally
        {
            docker.Dispose();
        }
    }

    private async Task StartContainerAsync(Uri endpoint, CancellationToken cancellationToken)
    {
        var phase = "container startup";
        try
        {
            // Opt out of Ryuk. Disposal stops the container and the named removal deletes it.
            container = new ContainerBuilder(Image)
                .WithDockerEndpoint(endpoint)
                .WithCleanUp(false)
                .WithName(Name)
                .WithLabel("job-tracker.fixture", "jt008-postgres")
                .WithLogger(NullLogger.Instance)
                .WithEnvironment("POSTGRES_USER", Database)
                .WithEnvironment("POSTGRES_DB", Database)
                .WithEnvironment("POSTGRES_PASSWORD", settings.Password ?? throw new InvalidOperationException("Fixture password is missing."))
                .WithEnvironment("POSTGRES_HOST_AUTH_METHOD", "scram-sha-256")
                .WithPortBinding(PostgresPort, assignRandomHostPort: true)
                .WithCreateParameterModifier(parameters =>
                {
                    parameters.User = "70:70";
                    var hostConfig = parameters.HostConfig
                        ?? throw new InvalidOperationException("Docker host configuration is missing.");
                    hostConfig.PortBindings = new Dictionary<string, IList<PortBinding>>
                    {
                        ["5432/tcp"] = [new PortBinding { HostIP = Loopback, HostPort = "0" }],
                    };
                    // PostgreSQL 18 declares this volume at the parent of PGDATA. Running as postgres avoids gosu.
                    hostConfig.Tmpfs = new Dictionary<string, string>
                    {
                        ["/var/lib/postgresql"] = "rw,size=256m,uid=70,gid=70,mode=0700",
                    };
                    hostConfig.CapDrop = ["ALL"];
                    hostConfig.SecurityOpt = ["no-new-privileges"];
                })
                .Build();

            await container.StartAsync(cancellationToken);
            phase = "loopback mapping verification";
            var inspected = await docker.Containers.InspectContainerAsync(Name, cancellationToken);
            settings.Port = VerifyPort(inspected, container.GetMappedPublicPort(PostgresPort));
            phase = "authenticated TCP readiness";
            await WaitForAuthenticatedTcpAsync(cancellationToken);
        }
        catch (Exception)
        {
            throw new InvalidOperationException(
                $"PostgreSQL fixture failed during {phase}. The shared startup limit is {StartupLimit.TotalSeconds} seconds. " +
                "Check Docker, the pinned image, and available resources. Provider output is withheld to protect credentials.");
        }
    }

    private static int VerifyPort(ContainerInspectResponse inspected, int mappedPort)
    {
        var expectedPort = mappedPort.ToString(CultureInfo.InvariantCulture);
        if (mappedPort <= 0 || mappedPort == PostgresPort ||
            inspected.NetworkSettings?.Ports is not { } ports ||
            !ports.TryGetValue("5432/tcp", out var bindings) ||
            bindings is not [{ HostIP: Loopback } binding] || binding.HostPort != expectedPort ||
            ports.Values.Count(mapped => mapped is { Count: > 0 }) != 1)
        {
            throw new InvalidOperationException("Expected exactly one dynamically assigned IPv4 loopback port.");
        }

        return mappedPort;
    }

    private async Task WaitForAuthenticatedTcpAsync(CancellationToken cancellationToken)
    {
        using var retry = new PeriodicTimer(TimeSpan.FromMilliseconds(250));
        do
        {
            try
            {
                await using var connection = CreateConnection();
                await connection.OpenAsync(cancellationToken);
                await using var probe = new NpgsqlCommand("SELECT 1", connection);
                if (await probe.ExecuteScalarAsync(cancellationToken) is 1)
                    return;
            }
            catch (NpgsqlException exception) when (exception.IsTransient)
            {
                // The temporary init server only accepts local sockets. Retry until the final TCP server is ready.
            }
        }
        while (await retry.WaitForNextTickAsync(cancellationToken));
    }

    internal static Uri LocalDockerEndpoint()
    {
        var configured = Environment.GetEnvironmentVariable("DOCKER_HOST");
        var address = configured ?? (OperatingSystem.IsWindows() ? "npipe://./pipe/docker_engine" : "unix:///var/run/docker.sock");
        if (Uri.TryCreate(address, UriKind.Absolute, out var endpoint) &&
            (endpoint is { Scheme: "unix", Host: "" } or { Scheme: "npipe", Host: "." }))
        {
            return endpoint;
        }

        throw new InvalidOperationException("PostgreSQL tests require a local Docker Unix socket or Windows named pipe.");
    }

    internal static DockerClient CreateDockerClient(Uri endpoint) =>
        new DockerClientBuilder().WithEndpoint(endpoint).WithLogger(NullLogger.Instance).Build();

    private static async Task VerifyLocalEngineAsync(DockerClient docker, CancellationToken cancellationToken)
    {
        try
        {
            using var check = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            check.CancelAfter(TimeSpan.FromSeconds(10));
            var engine = await docker.System.GetVersionAsync(check.Token);
            if (engine.Os == "linux" && System.Version.TryParse(engine.Version, out var version) && version.Major >= 28)
                return;
        }
        catch (Exception)
        {
            docker.Dispose();
            throw new InvalidOperationException("Local Docker is unavailable. Start Docker and run the PostgreSQL suite again.");
        }

        docker.Dispose();
        throw new InvalidOperationException("PostgreSQL tests require Docker Engine 28 or later in Linux container mode.");
    }
}
