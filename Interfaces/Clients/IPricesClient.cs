using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of prices. Use the query parameters to page through results. By default, Paddle returns prices that are active. Use the status query parameter to return prices that are archived. Use the include parameter to include the related product entity in the response.</summary>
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
    /// <param name="priceId">Paddle ID of the price entity to work with..</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<PriceWithProductCollectionIncludes>> GetAsync(string priceId, GetPriceQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Update a price. <c>PATCH /prices/{price_id}</c>.</summary>
    /// <param name="priceId">Paddle ID of the price entity to work with..</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Price>> UpdateAsync(string priceId, PriceUpdate body, CancellationToken cancellationToken = default);
}
