using System.CommandLine;
using OCLive.Tools.Publishing;

namespace OCLive.Tools.Cli;

internal sealed class WebPublishCommand
{
    private readonly WebPublisher _webPublisher;

    public WebPublishCommand(WebPublisher webPublisher)
    {
        _webPublisher = webPublisher;
    }

    public void Configure(Command command)
    {
        command.SetAction(_ => _webPublisher.PublishAsync());
    }
}
