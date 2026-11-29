using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IDiscountsClient"/>
public sealed class DiscountsClient : ApiClientBase, IDiscountsClient
{
    /// <summary>Initializes a new instance of the <see cref="DiscountsClient"/> class.</summary>
    public DiscountsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<DiscountIncludes>> ListAsync(ListDiscountsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListDiscounts;
        return GetListAsync<DiscountIncludes>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Discount>> CreateAsync(DiscountCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateDiscount;
        return PostAsync<Discount>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<DiscountIncludes>> GetAsync(string discountId, GetDiscountQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (discountId is null) throw new ArgumentNullException(nameof(discountId));

        var path = ApiEndpoints.GetDiscount;
        path = path.Replace("{discount_id}", Uri.EscapeDataString(discountId));

        return GetAsync<DiscountIncludes>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Discount>> UpdateAsync(string discountId, DiscountUpdate body, CancellationToken cancellationToken = default)
    {
        if (discountId is null) throw new ArgumentNullException(nameof(discountId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateDiscount;
        path = path.Replace("{discount_id}", Uri.EscapeDataString(discountId));

        return PatchAsync<Discount>(path, body, null, cancellationToken);
    }
}
