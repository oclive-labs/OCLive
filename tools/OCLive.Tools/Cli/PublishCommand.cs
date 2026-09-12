using System.CommandLine;

namespace OCLive.Tools.Cli;

internal sealed class PublishCommand
{
    private readonly WebPublishCommand _webPublishCommand;
    private readonly ToolsPublishCommand _toolsPublishCommand;

    public PublishCommand(
        WebPublishCommand webPublishCommand,
        ToolsPublishCommand toolsPublishCommand
    )
    {
        _webPublishCommand = webPublishCommand;
        _toolsPublishCommand = toolsPublishCommand;
    }

    public Command Create()
    {
        var command = new Command("publish", "Publish OCLive applications or tools.");
        _webPublishCommand.Configure(command);
        command.Subcommands.Add(_toolsPublishCommand.Create());
        return command;
    }
}
