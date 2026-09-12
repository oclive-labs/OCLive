using System.CommandLine;
using OCLive.Tools.Options;
using OCLive.Tools.Publishing;

namespace OCLive.Tools.Cli;

internal sealed class ToolsPublishCommand
{
    private readonly ToolPublisher _toolPublisher;

    public ToolsPublishCommand(ToolPublisher toolPublisher)
    {
        _toolPublisher = toolPublisher;
    }

    public Command Create()
    {
        var command = new Command(
            "tools",
            "Publish OCLive.Tools and update the repository-local tool manifest."
        );
        var versionOption = new Option<string>("--version")
        {
            Description = "Required semantic version for the package.",
            Required = true,
        };
        var dryRunOption = new Option<bool>("--dry-run")
        {
            Description = "Pack without publishing or updating the manifest.",
        };

        versionOption.Validators.Add(result =>
        {
            var version = result.GetValue(versionOption);

            if (version is not null && !ToolPublishOptions.IsValidVersion(version))
            {
                result.AddError($"Invalid package version: {version}");
            }
        });

        command.Options.Add(versionOption);
        command.Options.Add(dryRunOption);
        command.SetAction(parseResult =>
        {
            var options = new ToolPublishOptions(
                parseResult.GetValue(versionOption)!,
                parseResult.GetValue(dryRunOption)
            );

            return _toolPublisher.PublishAsync(options);
        });

        return command;
    }
}
