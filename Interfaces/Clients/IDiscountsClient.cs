using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing discounts endpoints. Each method names the operation and path it sends.</summary>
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
    /// <param name="discountId">Paddle ID of the discount entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="discountId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="discountId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<DiscountIncludes>> GetAsync(string discountId, GetDiscountQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Update a discount. <c>PATCH /discounts/{discount_id}</c>.</summary>
    /// <param name="discountId">Paddle ID of the discount entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="discountId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="discountId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Discount>> UpdateAsync(string discountId, DiscountUpdate body, CancellationToken cancellationToken = default);
}
