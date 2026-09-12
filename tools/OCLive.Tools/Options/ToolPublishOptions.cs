using System.Text.RegularExpressions;

namespace OCLive.Tools.Options;

internal sealed record ToolPublishOptions(string Version, bool DryRun)
{
    private static readonly Regex SemanticVersionPattern = new(
        "^(0|[1-9]\\d*)\\.(0|[1-9]\\d*)\\.(0|[1-9]\\d*)(?:-[0-9A-Za-z-]+(?:\\.[0-9A-Za-z-]+)*)?(?:\\+[0-9A-Za-z-]+(?:\\.[0-9A-Za-z-]+)*)?$",
        RegexOptions.CultureInvariant
    );

    public static bool IsValidVersion(string version)
    {
        return !string.IsNullOrWhiteSpace(version) && SemanticVersionPattern.IsMatch(version);
    }
}
