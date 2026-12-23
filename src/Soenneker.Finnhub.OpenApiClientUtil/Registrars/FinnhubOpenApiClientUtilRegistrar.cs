using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Finnhub.HttpClients.Registrars;
using Soenneker.Finnhub.OpenApiClientUtil.Abstract;

namespace Soenneker.Finnhub.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class FinnhubOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="FinnhubOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddFinnhubOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddFinnhubOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IFinnhubOpenApiClientUtil, FinnhubOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="FinnhubOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddFinnhubOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddFinnhubOpenApiHttpClientAsSingleton()
                .TryAddScoped<IFinnhubOpenApiClientUtil, FinnhubOpenApiClientUtil>();

        return services;
    }
}
