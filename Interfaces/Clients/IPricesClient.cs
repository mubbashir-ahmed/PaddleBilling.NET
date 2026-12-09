using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing prices endpoints. Each method names the operation and path it sends.</summary>
public interface IPricesClient : IApiClient
{
    /// <summary>List prices. <c>GET /prices</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<PriceIncludes>> ListAsync(ListPricesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a price. <c>POST /prices</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Price>> CreateAsync(PriceCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get a price. <c>GET /prices/{price_id}</c>.</summary>
    /// <param name="priceId">Paddle ID of the price entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="priceId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="priceId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<PriceWithProductCollectionIncludes>> GetAsync(string priceId, GetPriceQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Update a price. <c>PATCH /prices/{price_id}</c>.</summary>
    /// <param name="priceId">Paddle ID of the price entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="priceId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="priceId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Price>> UpdateAsync(string priceId, PriceUpdate body, CancellationToken cancellationToken = default);
}
