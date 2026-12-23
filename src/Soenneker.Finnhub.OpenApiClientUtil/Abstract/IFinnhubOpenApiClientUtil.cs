using Soenneker.Finnhub.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Finnhub.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IFinnhubOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached Finnhub client.</summary>
    ValueTask<FinnhubOpenApiClient> Get(CancellationToken cancellationToken = default);
}
