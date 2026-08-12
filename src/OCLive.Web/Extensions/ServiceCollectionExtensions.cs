using Microsoft.Extensions.DependencyInjection;

namespace OCLive.Web.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOCLiveWebServices(this IServiceCollection services)
    {
        services.AddControllers();

        services
            .AddRazorComponents()
            .AddInteractiveServerComponents()
            .AddInteractiveWebAssemblyComponents();

        return services;
    }
}
