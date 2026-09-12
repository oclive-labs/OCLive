using System.CommandLine;
using OCLive.Tools.Infrastructure;

namespace OCLive.Tools.Cli;

internal sealed class FormatCommand
{
    private static readonly string[] FormattingArguments =
    [
        "csharpier",
        "format",
        "src",
        "tests",
        "tools",
    ];

    private readonly DotnetCliRunner _dotnetCliRunner;
    private readonly RepositoryRootLocator _repositoryRootLocator;

    public FormatCommand(
        DotnetCliRunner dotnetCliRunner,
        RepositoryRootLocator repositoryRootLocator
    )
    {
        _dotnetCliRunner = dotnetCliRunner;
        _repositoryRootLocator = repositoryRootLocator;
    }

    public Command Create()
    {
        var command = new Command(
            "format",
            "Format C# code in the src, tests, and tools directories."
        );
        command.SetAction(_ => ExecuteAsync());
        return command;
    }

    private async Task<int> ExecuteAsync()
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

        return await _dotnetCliRunner.RunAsync(repositoryRoot, FormattingArguments);
    }
}
