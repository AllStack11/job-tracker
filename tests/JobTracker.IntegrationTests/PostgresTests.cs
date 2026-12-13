using Docker.DotNet;
using Npgsql;
using Xunit;
using Xunit.Sdk;

namespace JobTracker.IntegrationTests;

[Trait("Suite", "Database")]
public sealed class PostgresTests
{
    [Fact]
    public async Task IsolatedFixtures_AuthenticateRoundTripAndRemoveBothContainers()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        string first;
        string second;
        await using (var primary = await PostgresFixture.StartAsync(cancellationToken))
        await using (var secondary = await PostgresFixture.StartAsync(cancellationToken))
        {
            first = primary.Name;
            second = secondary.Name;
            Assert.NotEqual(primary.Port, secondary.Port);

            // The same table and key can coexist with different values on two live servers.
            await Task.WhenAll(
                AssertRoundTripAsync(primary, 41, cancellationToken),
                AssertRoundTripAsync(secondary, 42, cancellationToken));

            await using var rejected = primary.CreateConnection(useWrongPassword: true);
            var error = await Assert.ThrowsAsync<PostgresException>(() => rejected.OpenAsync(cancellationToken));
            Assert.Equal(PostgresErrorCodes.InvalidPassword, error.SqlState);
        }

        await AssertContainerRemovedAsync(first, cancellationToken);
        await AssertContainerRemovedAsync(second, cancellationToken);
    }

    [Fact]
    public async Task FailedAssertion_RemovesTheFixtureContainer()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var fixture = await PostgresFixture.StartAsync(cancellationToken);
        await Assert.ThrowsAsync<EqualException>(async () =>
        {
            await using (fixture)
            await using (var connection = fixture.CreateConnection())
            {
                await connection.OpenAsync(cancellationToken);
                await using var command = new NpgsqlCommand("SELECT 1", connection);
                // Exercise real assertion failure and verify that unwinding still deletes the container.
                Assert.Equal<object?>(2, await command.ExecuteScalarAsync(cancellationToken));
            }
        });

        await AssertContainerRemovedAsync(fixture.Name, cancellationToken);
    }

    private static async Task AssertRoundTripAsync(
        PostgresFixture fixture, int sentinel, CancellationToken cancellationToken)
    {
        await using var connection = fixture.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        Assert.Equal(18, connection.PostgreSqlVersion.Major);

        await using var create = new NpgsqlCommand(
            "CREATE TABLE fixture_sentinel (id integer PRIMARY KEY, value integer NOT NULL)", connection);
        await create.ExecuteNonQueryAsync(cancellationToken);
        await using var insert = new NpgsqlCommand(
            "INSERT INTO fixture_sentinel (id, value) VALUES (1, $1)", connection);
        insert.Parameters.Add(new NpgsqlParameter<int> { TypedValue = sentinel });
        Assert.Equal(1, await insert.ExecuteNonQueryAsync(cancellationToken));

        // Reopen over TCP to read the committed value, independent of the writing session.
        await connection.CloseAsync();
        await connection.OpenAsync(cancellationToken);
        await using var read = new NpgsqlCommand("SELECT value FROM fixture_sentinel WHERE id = 1", connection);
        Assert.Equal(sentinel, Assert.IsType<int>(await read.ExecuteScalarAsync(cancellationToken)));
    }

    private static async Task AssertContainerRemovedAsync(string name, CancellationToken cancellationToken)
    {
        using var docker = PostgresFixture.CreateDockerClient(PostgresFixture.LocalDockerEndpoint());
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(10));
        await Assert.ThrowsAsync<DockerContainerNotFoundException>(() =>
            docker.Containers.InspectContainerAsync(name, timeout.Token));
    }
}
