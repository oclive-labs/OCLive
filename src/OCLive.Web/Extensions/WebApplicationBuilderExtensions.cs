namespace OCLive.Web.Extensions;

public static class WebApplicationBuilderExtensions
{
    public static WebApplicationBuilder AddOCLiveUserConfiguration(
        this WebApplicationBuilder builder,
        string[] args
    )
    {
        var configPath = "appsettings.override.json";

        builder.Configuration.AddJsonFile(configPath, true);
        builder.Configuration.AddEnvironmentVariables();
        builder.Configuration.AddCommandLine(args);

        return builder;
    }
}
