using OCLive.Tools.Infrastructure;

namespace OCLive.Tools.Publishing;

internal sealed class WebPublisher
{
    private const string WebProjectRelativePath = "src/OCLive.Web/OCLive.Web.csproj";
    private const string Configuration = "Release";
    private const string OutputDirectoryName = "publish";

    private readonly DotnetCliRunner _dotnetCliRunner;
    private readonly RepositoryRootLocator _repositoryRootLocator;

    public WebPublisher(
        DotnetCliRunner dotnetCliRunner,
        RepositoryRootLocator repositoryRootLocator
    )
    {
        _dotnetCliRunner = dotnetCliRunner;
        _repositoryRootLocator = repositoryRootLocator;
    }

    public async Task<int> PublishAsync()
    {
        string repositoryRoot;

        try
        {
            repositoryRoot = _repositoryRootLocator.Find();
        }
        catch (InvalidOperationException exception)
        {
            Console.Error.WriteLine(exception.Message);
            return 1;
        }

        var projectPath = Path.Combine(repositoryRoot, WebProjectRelativePath);
        var outputDirectory = GetOutputDirectory(repositoryRoot);

        if (!File.Exists(projectPath))
        {
            Console.Error.WriteLine($"The web project was not found: {projectPath}");
            return 1;
        }

        Console.WriteLine($"Publishing OCLive.Web to {outputDirectory}...");

        var exitCode = await _dotnetCliRunner.RunAsync(
            repositoryRoot,
            "publish",
            projectPath,
            "--configuration",
            Configuration,
            "--output",
            outputDirectory,
            "--no-restore"
        );

        if (exitCode != 0)
        {
            Console.Error.WriteLine("The web project was not published successfully.");
            return exitCode;
        }

        Console.WriteLine($"Published OCLive.Web to {outputDirectory}.");
        return 0;
    }

    private static string GetOutputDirectory(string repositoryRoot)
    {
        return Path.GetFullPath(Path.Combine(repositoryRoot, OutputDirectoryName));
    }
}
