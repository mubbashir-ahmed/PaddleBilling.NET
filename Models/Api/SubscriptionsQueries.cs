using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /subscriptions</c>.</summary>
/// <remarks>
/// <para><see cref="PaddleBillingListQuery.OrderBy"/>: Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: id.</para>
/// <para><see cref="PaddleBillingListQuery.PerPage"/>: Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</para>
/// </remarks>
public sealed class ListSubscriptionsQuery : PaddleBillingListQuery
{
    /// <summary>Return only the IDs specified. Use a comma-separated list to get multiple entities.</summary>
    public IReadOnlyList<string>? Id { get; set; }

    /// <summary>Return entities related to the specified address. Use a comma-separated list to specify multiple address IDs.</summary>
    public IReadOnlyList<string>? AddressId { get; set; }

    /// <summary>Return entities that match the specified collection mode.</summary>
    public CollectionMode? CollectionMode { get; set; }

    /// <summary>Return entities related to the specified customer. Use a comma-separated list to specify multiple customer IDs.</summary>
    public IReadOnlyList<string>? CustomerId { get; set; }

    /// <summary>Return entities related to the specified price. Use a comma-separated list to specify multiple price IDs.</summary>
    public IReadOnlyList<string>? PriceId { get; set; }

    /// <summary>Return subscriptions that have a scheduled change. Use a comma-separated list to specify multiple scheduled change actions.</summary>
    public IReadOnlyList<ScheduledChangeActionQuery>? ScheduledChangeAction { get; set; }

    /// <summary>Return entities next billed at a specific time. Pass null to return entities with no next billing date.</summary>
    public IReadOnlyList<string>? NextBilledAt { get; set; }

    /// <summary>Return entities that match the specified status. Use a comma-separated list to specify multiple status values.</summary>
    public IReadOnlyList<SubscriptionStatusQuery>? Status { get; set; }

    /// <inheritdoc />
    protected override void WriteFilters(QueryStringBuilder builder)
    {
        builder.AddList("id", Id);
        builder.AddList("address_id", AddressId);
        builder.AddEnum("collection_mode", CollectionMode);
        builder.AddList("customer_id", CustomerId);
        builder.AddList("price_id", PriceId);
        builder.AddEnumList("scheduled_change_action", ScheduledChangeAction);
        builder.AddList("next_billed_at", NextBilledAt);
        builder.AddEnumList("status", Status);
    }
}

/// <summary>Query parameters for <c>GET /subscriptions/{subscription_id}</c>.</summary>
public sealed class GetSubscriptionQuery : PaddleBillingQuery
{
    /// <summary>Include related entities in the response. Use a comma-separated list to specify multiple entities.</summary>
    public IReadOnlyList<SubscriptionInclude>? Include { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddEnumList("include", Include);
    }
}
