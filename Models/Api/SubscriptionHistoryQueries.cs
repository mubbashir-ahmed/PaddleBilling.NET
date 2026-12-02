using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /subscriptions/{subscription_id}/history</c>.</summary>
public sealed class ListSubscriptionHistoryQuery : PaddleBillingQuery, ICursorQuery
{
    /// <summary>Return history entries that match the specified action. Use a comma-separated list to specify multiple action values.</summary>
    public IReadOnlyList<SubscriptionHistoryActionQuery>? Action { get; set; }

    /// <summary>Return history entries that match the specified source. Use a comma-separated list to specify multiple source values.</summary>
    public IReadOnlyList<SubscriptionHistorySourceQuery>? Source { get; set; }

    /// <summary>Return history entries that match the specified actor type. Use a comma-separated list to specify multiple actor type values.</summary>
    public IReadOnlyList<SubscriptionHistoryActorTypeQuery>? ActorType { get; set; }

    /// <summary>Return history entries that match the specified actor ID. Use a comma-separated list to specify multiple actor ID values. Only applicable if actor_type is also selected.</summary>
    public IReadOnlyList<string>? ActorId { get; set; }

    /// <summary>Return history entries that match the specified reason. Use a comma-separated list to specify multiple reason values.</summary>
    public IReadOnlyList<SubscriptionHistoryReason>? Reason { get; set; }

    /// <summary>Return entities that occurred at a specific time. Use [LTE] (less than or equal to) or [GTE] (greater than or equal to) operators with an RFC 3339 datetime string. For example, occurred_at[LTE]=2023-04-18T17:03:26 or occurred_at[GTE]=2023-04-18T17:03:26.</summary>
    public string? OccurredAt { get; set; }

    /// <summary>Return entities after the specified Paddle ID when working with paginated endpoints. Used in the meta.pagination.next URL in responses for list operations.</summary>
    public string? After { get; set; }

    /// <summary>Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</summary>
    public int? PerPage { get; set; }

    /// <summary>Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[DESC]. Valid fields for ordering: id.</summary>
    public string? OrderBy { get; set; }

    /// <summary>Set to true to skip the count query on list operations. When set, meta.pagination.estimated_total returns -1 instead of an exact count.</summary>
    public string? SkipCount { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddEnumList("action", Action);
        builder.AddEnumList("source", Source);
        builder.AddEnumList("actor_type", ActorType);
        builder.AddList("actor_id", ActorId);
        builder.AddEnumList("reason", Reason);
        builder.Add("occurred_at", OccurredAt);
        builder.Add("after", After);
        builder.Add("per_page", PerPage);
        builder.Add("order_by", OrderBy);
    }

    /// <inheritdoc />
    protected override void ApplyHeadersCore(HttpRequestMessage request)
    {
        if (!string.IsNullOrEmpty(SkipCount)) request.Headers.TryAddWithoutValidation("Skip-Count", SkipCount);
    }
}
