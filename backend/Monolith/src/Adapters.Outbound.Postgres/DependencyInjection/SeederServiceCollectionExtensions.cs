using Adapters.Outbound.Postgres.Constants;
using Adapters.Outbound.Postgres.Options;
using Adapters.Outbound.Postgres.Seeders;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Adapters.Outbound.Postgres.DependencyInjection;

internal static class SeederServiceCollectionExtensions
{
    public static IServiceCollection AddSeeding(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AdminOptions>(configuration.GetSection(ConfigurationConstants.Admin));
        
        services.AddScoped<DbSeeder>();
        services.AddScoped<RoleSeeder>();
        services.AddScoped<AdminSeeder>();
        return services;
    }
}