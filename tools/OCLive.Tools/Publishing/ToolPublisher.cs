using OCLive.Tools.Infrastructure;
using OCLive.Tools.Options;

namespace OCLive.Tools.Publishing;

internal sealed class ToolPublisher
{
    private readonly DotnetCliRunner _dotnetCliRunner;
    private readonly RepositoryRootLocator _repositoryRootLocator;
    private readonly ToolPackageLayout _packageLayout;

    public ToolPublisher(
        DotnetCliRunner dotnetCliRunner,
        RepositoryRootLocator repositoryRootLocator,
        ToolPackageLayout packageLayout
    )
    {
        _dotnetCliRunner = dotnetCliRunner;
        _repositoryRootLocator = repositoryRootLocator;
        _packageLayout = packageLayout;
    }

    public async Task<int> PublishAsync(ToolPublishOptions options)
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

        var outputDirectory = _packageLayout.GetOutputDirectory(repositoryRoot);
        var packagePath = _packageLayout.GetPackagePath(repositoryRoot, options.Version);

        Directory.CreateDirectory(outputDirectory);
        DeleteExistingPackage(packagePath);

        Console.WriteLine($"Packing {ToolSettings.PackageId} {options.Version}...");

        var packExitCode = await _dotnetCliRunner.RunAsync(
            repositoryRoot,
            "pack",
            _packageLayout.GetProjectPath(repositoryRoot),
            "--configuration",
            "Release",
            "--output",
            outputDirectory,
            $"-p:PackageVersion={options.Version}"
        );

        if (packExitCode != 0)
        {
            Console.Error.WriteLine("The tool package was not created because dotnet pack failed.");
            return packExitCode;
        }

        if (!File.Exists(packagePath))
        {
            Console.Error.WriteLine($"Expected package was not created: {packagePath}");
            return 1;
        }

        Console.WriteLine($"Package created: {packagePath}");

        if (options.DryRun)
        {
            Console.WriteLine(
                "Dry run complete. The package was not published and the local tool was not updated."
            );
            return 0;
        }

        var apiKey = Environment.GetEnvironmentVariable(ToolSettings.ApiKeyEnvironmentVariable);

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.Error.WriteLine(
                $"Set the {ToolSettings.ApiKeyEnvironmentVariable} environment variable before publishing."
            );
            return 1;
        }

        Console.WriteLine($"Publishing package to {ToolSettings.DefaultNuGetSource}...");

        var pushExitCode = await _dotnetCliRunner.RunAsync(
            repositoryRoot,
            "nuget",
            "push",
            packagePath,
            "--source",
            ToolSettings.DefaultNuGetSource,
            "--api-key",
            apiKey
        );

        if (pushExitCode != 0)
        {
            Console.Error.WriteLine(
                "The package was not published successfully. The local tool was not updated."
            );
            return pushExitCode;
        }

        Console.WriteLine($"Updating the local tool manifest to {options.Version}...");

        var updateExitCode = await _dotnetCliRunner.RunAsync(
            repositoryRoot,
            "tool",
            "update",
            "--local",
            ToolSettings.PackageId,
            "--version",
            options.Version,
            "--source",
            ToolSettings.DefaultNuGetSource
        );

        if (updateExitCode != 0)
        {
            Console.Error.WriteLine(
                "The package was published, but the local tool manifest could not be updated."
            );
            return updateExitCode;
        }

        Console.WriteLine(
            $"Published {ToolSettings.PackageId} {options.Version} and updated "
                + $"{_packageLayout.GetManifestPath(repositoryRoot)}."
        );
        Console.WriteLine("Run the command again to use the newly published tool version.");
        return 0;
    }

    private static void DeleteExistingPackage(string packagePath)
    {
        if (File.Exists(packagePath))
        {
            File.Delete(packagePath);
        }
    }
}
