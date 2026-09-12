using OCLive.Tools.Infrastructure;

namespace OCLive.Tools.Publishing;

internal sealed class ToolPackageLayout
{
    public string GetOutputDirectory(string repositoryRoot)
    {
        return Path.Combine(repositoryRoot, "artifacts", "tools");
    }

    public string GetProjectPath(string repositoryRoot)
    {
        return Path.Combine(repositoryRoot, "tools", "OCLive.Tools", "OCLive.Tools.csproj");
    }

    public string GetPackagePath(string repositoryRoot, string version)
    {
        return Path.Combine(
            GetOutputDirectory(repositoryRoot),
            $"{ToolSettings.PackageId}.{version}.nupkg"
        );
    }

    public string GetManifestPath(string repositoryRoot)
    {
        return Path.Combine(repositoryRoot, "dotnet-tools.json");
    }
}
