using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Finnhub.HttpClients.Abstract;
using Soenneker.Finnhub.OpenApiClientUtil.Abstract;
using Soenneker.Finnhub.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Finnhub.OpenApiClientUtil;

public sealed class FinnhubOpenApiClientUtil : IFinnhubOpenApiClientUtil
{
    private readonly AsyncSingleton<FinnhubOpenApiClient> _client;

    public FinnhubOpenApiClientUtil(IFinnhubOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<FinnhubOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new FinnhubOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<FinnhubOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
