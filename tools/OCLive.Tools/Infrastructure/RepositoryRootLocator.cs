namespace OCLive.Tools.Infrastructure;

internal sealed class RepositoryRootLocator
{
    public string Find()
    {
        DirectoryInfo? directory = new(Directory.GetCurrentDirectory());

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "OCLive.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException(
            "Could not find the OCLive repository root. Run this command from the repository."
        );
    }
}
