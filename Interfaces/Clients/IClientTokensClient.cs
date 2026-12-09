using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing client tokens endpoints. Each method names the operation and path it sends.</summary>
public interface IClientTokensClient : IApiClient
{
    /// <summary>List client-side tokens. <c>GET /client-tokens</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<ClientToken>> ListAsync(ListClientTokensQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a client-side token. <c>POST /client-tokens</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<ClientToken>> CreateAsync(ClientTokenCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get a client-side token. <c>GET /client-tokens/{client_token_id}</c>.</summary>
    /// <param name="clientTokenId">Paddle ID of the client-side token entity.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="clientTokenId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="clientTokenId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<ClientToken>> GetAsync(string clientTokenId, CancellationToken cancellationToken = default);

    /// <summary>Update a client-side token. <c>PATCH /client-tokens/{client_token_id}</c>.</summary>
    /// <param name="clientTokenId">Paddle ID of the client-side token entity.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="clientTokenId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="clientTokenId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<ClientToken>> UpdateAsync(string clientTokenId, ClientTokenUpdate body, CancellationToken cancellationToken = default);
}
