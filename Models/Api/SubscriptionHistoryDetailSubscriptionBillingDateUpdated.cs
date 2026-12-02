namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_billing_date_updated actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionBillingDateUpdated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionBillingDateUpdatedAction? Action { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? NextBilledAt { get; set; }

    /// <summary>Billing period of the subscription after the billing date was updated.</summary>
    public TimePeriod? CurrentBillingPeriod { get; set; }

    /// <summary>Unique Paddle ID for this transaction entity, prefixed with txn_.</summary>
    public string? TransactionId { get; set; }

    /// <summary>How proration was calculated for this billing date change.</summary>
    public SubscriptionUpdateProrationBillingMode? ProrationBillingMode { get; set; }
}
