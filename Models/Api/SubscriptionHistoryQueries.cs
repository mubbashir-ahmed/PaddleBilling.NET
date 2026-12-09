using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /subscriptions/{subscription_id}/history</c>.</summary>
/// <remarks>
/// <para><see cref="PaddleBillingListQuery.OrderBy"/>: Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[DESC]. Valid fields for ordering: id.</para>
/// <para><see cref="PaddleBillingListQuery.PerPage"/>: Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</para>
/// </remarks>
public sealed class ListSubscriptionHistoryQuery : PaddleBillingListQuery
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

    /// <inheritdoc />
    protected override void WriteFilters(QueryStringBuilder builder)
    {
        builder.AddEnumList("action", Action);
        builder.AddEnumList("source", Source);
        builder.AddEnumList("actor_type", ActorType);
        builder.AddList("actor_id", ActorId);
        builder.AddEnumList("reason", Reason);
        builder.Add("occurred_at", OccurredAt);
    }
}
