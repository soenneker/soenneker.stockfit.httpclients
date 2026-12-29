using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.StockFit.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for StockFit.
/// </summary>
public interface IStockFitOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached StockFit client.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}
