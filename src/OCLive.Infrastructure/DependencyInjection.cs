using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MySql.Data.MySqlClient;
using OCLive.Infrastructure.Configuration;
using OCLive.Infrastructure.Persistence;

namespace OCLive.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOCLiveInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services
            .AddOptions<MySqlOptions>()
            .Bind(configuration.GetSection(MySqlOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddDbContext<OCLiveDbContext>(
            (serviceProvider, options) =>
            {
                var mysqlOptions = serviceProvider
                    .GetRequiredService<IOptions<MySqlOptions>>()
                    .Value;

                options.UseMySQL(BuildMySqlConnectionString(mysqlOptions));
            }
        );

        return services;
    }

    private static string BuildMySqlConnectionString(MySqlOptions options)
    {
        var builder = new MySqlConnectionStringBuilder
        {
            Server = options.Server,
            Port = options.Port,
            Database = options.Database,
            UserID = options.UserId,
            Password = options.Password,
        };

        return builder.ConnectionString;
    }
}
