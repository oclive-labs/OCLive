using System.CommandLine;
using OCLive.Tools.Infrastructure;
using OCLive.Tools.Publishing;

namespace OCLive.Tools.Cli;

internal sealed class CliApplication
{
    private readonly FormatCommand _formatCommand;
    private readonly PublishCommand _publishCommand;

    public CliApplication(FormatCommand formatCommand, PublishCommand publishCommand)
    {
        _formatCommand = formatCommand;
        _publishCommand = publishCommand;
    }

    public static CliApplication Create()
    {
        var dotnetCliRunner = new DotnetCliRunner();
        var repositoryRootLocator = new RepositoryRootLocator();
        var packageLayout = new ToolPackageLayout();
        var toolPublisher = new ToolPublisher(
            dotnetCliRunner,
            repositoryRootLocator,
            packageLayout
        );
        var webPublisher = new WebPublisher(dotnetCliRunner, repositoryRootLocator);

        return new CliApplication(
            new FormatCommand(dotnetCliRunner, repositoryRootLocator),
            new PublishCommand(
                new WebPublishCommand(webPublisher),
                new ToolsPublishCommand(toolPublisher)
            )
        );
    }

    public Task<int> RunAsync(string[] args)
    {
        var rootCommand = new RootCommand("OCLive command-line tools");
        rootCommand.Subcommands.Add(_formatCommand.Create());
        rootCommand.Subcommands.Add(_publishCommand.Create());
        rootCommand.SetAction(_ =>
        {
            Console.WriteLine("Use --help to list available commands.");
            return Task.FromResult(0);
        });

        return rootCommand.Parse(args).InvokeAsync();
    }
}
