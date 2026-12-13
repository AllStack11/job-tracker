using System.Diagnostics;
using System.Text.Json;
using System.Xml.Linq;
using Xunit;

namespace JobTracker.ArchitectureTests;

public sealed class ProjectGraphTests
{
    private const string Api = "apps/api/JobTracker.Api.csproj";
    private const string Worker = "apps/worker/JobTracker.Worker.csproj";
    private const string Library = "src/Example.csproj";

    [Fact]
    public async Task SolutionProjects_RespectHostBoundariesAndHaveNoCycles()
    {
        var root = FindRepositoryRoot();
        var solution = XDocument.Load(Path.Combine(root, "JobTracker.slnx"));
        var projects = solution.Descendants("Project")
            .Select(project => (string?)project.Attribute("Path") ?? throw new InvalidDataException("Missing project path."))
            .Where(path => !path.StartsWith("tests/", StringComparison.Ordinal))
            .Select(path => NormalizePath(root, path))
            .ToArray();

        Assert.Contains(Api, projects);
        Assert.Contains(Worker, projects);

        var graph = new Dictionary<string, string[]>(StringComparer.Ordinal);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(1));
        var pending = new Queue<string>(projects);
        while (pending.TryDequeue(out var project))
        {
            if (graph.ContainsKey(project))
                continue;

            var references = await ReadProjectReferencesAsync(root, project, timeout.Token);
            graph.Add(project, references);
            foreach (var reference in references)
                pending.Enqueue(reference);
        }

        Assert.Empty(FindHostEdges(graph));
        Assert.False(ContainsCycle(graph), "Production project references contain a cycle.");
    }

    [Fact]
    public void SharedLibraryGraph_IsAllowed()
    {
        var graph = new Dictionary<string, string[]> { [Api] = [Library], [Worker] = [Library], [Library] = [] };

        Assert.Empty(FindHostEdges(graph));
        Assert.False(ContainsCycle(graph));
    }

    [Theory]
    [InlineData(Api, Worker)]
    [InlineData(Worker, Api)]
    public void HostReference_IsRejected(string source, string target)
    {
        var graph = new Dictionary<string, string[]> { [source] = [target], [target] = [] };

        Assert.Equal((source, target), Assert.Single(FindHostEdges(graph)));
        Assert.False(ContainsCycle(graph));
    }

    [Fact]
    public void IndirectCycle_IsRejected()
    {
        var graph = new Dictionary<string, string[]> { [Api] = [Library], [Worker] = [], [Library] = [Api] };

        Assert.Empty(FindHostEdges(graph));
        Assert.True(ContainsCycle(graph));
    }

    private static IEnumerable<(string Source, string Target)> FindHostEdges(
        IReadOnlyDictionary<string, string[]> graph) =>
        from source in new[] { Api, Worker }
        from target in graph[source]
        where target is Api or Worker
        select (source, target);

    private static bool ContainsCycle(IReadOnlyDictionary<string, string[]> graph)
    {
        // Only edges to projects on the current traversal path are cycles. Shared dependencies are valid.
        var inProgress = new HashSet<string>(StringComparer.Ordinal);
        var complete = new HashSet<string>(StringComparer.Ordinal);
        return graph.Keys.Any(Visit);

        bool Visit(string project)
        {
            if (complete.Contains(project))
                return false;
            if (!inProgress.Add(project))
                return true;
            if (graph[project].Any(Visit))
                return true;

            inProgress.Remove(project);
            complete.Add(project);
            return false;
        }
    }

    private static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "JobTracker.slnx")))
                return directory.FullName;
        }

        throw new DirectoryNotFoundException("Run the architecture suite from a built repository checkout.");
    }

    private static async Task<string[]> ReadProjectReferencesAsync(
        string root, string project, CancellationToken cancellationToken)
    {
        // Ask MSBuild for evaluated items so imported and conditional references are included.
        var startInfo = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        startInfo.ArgumentList.Add("msbuild");
        startInfo.ArgumentList.Add(project);
        startInfo.ArgumentList.Add("-nologo");
        startInfo.ArgumentList.Add("-getItem:ProjectReference");

        using var process = Process.Start(startInfo) ?? throw new InvalidOperationException("Could not start MSBuild.");
        var output = process.StandardOutput.ReadToEndAsync(cancellationToken);
        var errors = process.StandardError.ReadToEndAsync(cancellationToken);
        try
        {
            await process.WaitForExitAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (!process.HasExited)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }

        Assert.True(process.ExitCode == 0, $"MSBuild could not evaluate {project}. {await errors}\n{await output}");
        using var result = JsonDocument.Parse(await output);
        return result.RootElement.GetProperty("Items").GetProperty("ProjectReference").EnumerateArray()
            .Select(item => NormalizePath(root, item.GetProperty("FullPath").GetString()
                ?? throw new InvalidDataException("Missing ProjectReference full path.")))
            .ToArray();
    }

    private static string NormalizePath(string root, string path) =>
        Path.GetRelativePath(root, Path.GetFullPath(path, root)).Replace('\\', '/');
}
