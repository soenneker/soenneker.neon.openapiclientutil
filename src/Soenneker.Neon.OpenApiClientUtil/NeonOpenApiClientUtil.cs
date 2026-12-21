using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Neon.HttpClients.Abstract;
using Soenneker.Neon.OpenApiClientUtil.Abstract;
using Soenneker.Neon.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Neon.OpenApiClientUtil;

/// <inheritdoc cref="INeonOpenApiClientUtil" />
public sealed class NeonOpenApiClientUtil : INeonOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<NeonOpenApiClient> _client;

    public NeonOpenApiClientUtil(INeonOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<NeonOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (INeonOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new NeonOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<NeonOpenApiClient> Get(CancellationToken cancellationToken = default)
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
