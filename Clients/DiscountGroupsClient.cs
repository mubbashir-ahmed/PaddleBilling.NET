using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IDiscountGroupsClient"/>
public sealed class DiscountGroupsClient : ApiClientBase, IDiscountGroupsClient
{
    /// <summary>Initializes a new instance of the <see cref="DiscountGroupsClient"/> class.</summary>
    public DiscountGroupsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<DiscountGroup>> ListAsync(ListDiscountGroupsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListDiscountGroups;
        return GetListAsync<DiscountGroup>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<DiscountGroup>> CreateAsync(DiscountGroupCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateDiscountGroup;
        return PostAsync<DiscountGroup>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<DiscountGroup>> GetAsync(string discountGroupId, CancellationToken cancellationToken = default)
    {
        if (discountGroupId is null) throw new ArgumentNullException(nameof(discountGroupId));

        var path = ApiEndpoints.GetDiscountGroup;
        path = path.Replace("{discount_group_id}", Uri.EscapeDataString(discountGroupId));

        return GetAsync<DiscountGroup>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<DiscountGroup>> UpdateAsync(string discountGroupId, DiscountGroupUpdate body, CancellationToken cancellationToken = default)
    {
        if (discountGroupId is null) throw new ArgumentNullException(nameof(discountGroupId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateDiscountGroup;
        path = path.Replace("{discount_group_id}", Uri.EscapeDataString(discountGroupId));

        return PatchAsync<DiscountGroup>(path, body, null, cancellationToken);
    }
}
