using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing discount groups endpoints. Each method names the operation and path it sends.</summary>
public interface IDiscountGroupsClient : IApiClient
{
    /// <summary>List discount groups. <c>GET /discount-groups</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<DiscountGroup>> ListAsync(ListDiscountGroupsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a discount group. <c>POST /discount-groups</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<DiscountGroup>> CreateAsync(DiscountGroupCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get a discount group. <c>GET /discount-groups/{discount_group_id}</c>.</summary>
    /// <param name="discountGroupId">Paddle ID of the discount group entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="discountGroupId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="discountGroupId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<DiscountGroup>> GetAsync(string discountGroupId, CancellationToken cancellationToken = default);

    /// <summary>Update a discount group. <c>PATCH /discount-groups/{discount_group_id}</c>.</summary>
    /// <param name="discountGroupId">Paddle ID of the discount group entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="discountGroupId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="discountGroupId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<DiscountGroup>> UpdateAsync(string discountGroupId, DiscountGroupUpdate body, CancellationToken cancellationToken = default);
}
