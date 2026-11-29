using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of discounts. Use the query parameters to page through results. By default, Paddle returns discounts that are active. Use the status query parameter to return discounts that are archived.</summary>
public interface IDiscountsClient : IApiClient
{
    /// <summary>List discounts. <c>GET /discounts</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<DiscountIncludes>> ListAsync(ListDiscountsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a discount. <c>POST /discounts</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Discount>> CreateAsync(DiscountCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get a discount. <c>GET /discounts/{discount_id}</c>.</summary>
    /// <param name="discountId">Paddle ID of the discount entity to work with..</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<DiscountIncludes>> GetAsync(string discountId, GetDiscountQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Update a discount. <c>PATCH /discounts/{discount_id}</c>.</summary>
    /// <param name="discountId">Paddle ID of the discount entity to work with..</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Discount>> UpdateAsync(string discountId, DiscountUpdate body, CancellationToken cancellationToken = default);
}
