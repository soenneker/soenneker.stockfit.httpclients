using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.StockFit.HttpClients.Abstract;
using Soenneker.Utils.HttpClientCache.Registrar;

namespace Soenneker.StockFit.HttpClients.Registrars;

/// <summary>
/// Registers the OpenAPI HttpClient wrapper for dependency injection.
/// </summary>
public static class StockFitOpenApiHttpClientRegistrar
{
    /// <summary>
    /// Adds <see cref="StockFitOpenApiHttpClient"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddStockFitOpenApiHttpClientAsSingleton(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddSingleton<IStockFitOpenApiHttpClient, StockFitOpenApiHttpClient>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="StockFitOpenApiHttpClient"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddStockFitOpenApiHttpClientAsScoped(this IServiceCollection services)
    {
        services.AddHttpClientCacheAsSingleton()
                .TryAddScoped<IStockFitOpenApiHttpClient, StockFitOpenApiHttpClient>();

        return services;
    }
}
