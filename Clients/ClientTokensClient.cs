using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IClientTokensClient"/>
public sealed class ClientTokensClient : ApiClientBase, IClientTokensClient
{
    /// <summary>Initializes a new instance of the <see cref="ClientTokensClient"/> class.</summary>
    public ClientTokensClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<ClientToken>> ListAsync(ListClientTokensQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListClientTokens;
        return GetListAsync<ClientToken>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<ClientToken>> CreateAsync(ClientTokenCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateClientToken;
        return PostAsync<ClientToken>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<ClientToken>> GetAsync(string clientTokenId, CancellationToken cancellationToken = default)
    {
        if (clientTokenId is null) throw new ArgumentNullException(nameof(clientTokenId));

        var path = ApiEndpoints.GetClientToken;
        path = path.Replace("{client_token_id}", Uri.EscapeDataString(clientTokenId));

        return GetAsync<ClientToken>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<ClientToken>> UpdateAsync(string clientTokenId, ClientTokenUpdate body, CancellationToken cancellationToken = default)
    {
        if (clientTokenId is null) throw new ArgumentNullException(nameof(clientTokenId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateClientToken;
        path = path.Replace("{client_token_id}", Uri.EscapeDataString(clientTokenId));

        return PatchAsync<ClientToken>(path, body, null, cancellationToken);
    }
}
