using Microsoft.Extensions.DependencyInjection;

namespace Adapters.Outbound.Postgres.DependencyInjection;

internal static class QueriesServiceCollectionExtensions
{
    public static IServiceCollection AddQueries(this IServiceCollection services)
    {
        var assembly = typeof(QueriesServiceCollectionExtensions).Assembly;
        var queriesTypes = assembly
            .DefinedTypes
            .Where(type =>
                type is { IsClass: true, IsAbstract: false } &&
                type.Name.EndsWith("Queries", StringComparison.Ordinal));

        foreach (var queriesType in queriesTypes)
        {
            var implementationType = queriesType.AsType();

            var interfaces = queriesType
                .GetInterfaces()
                .Where(type =>
                    type.Name.EndsWith("Queries", StringComparison.Ordinal));

            foreach (var serviceType in interfaces)
            {
                services.AddScoped(serviceType, implementationType);
            }
        }

        return services;
    }
}