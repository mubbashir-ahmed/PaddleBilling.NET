namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_activated actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionActivated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionActivatedAction? Action { get; set; }

    /// <summary>Status of the subscription after activation.</summary>
    public StatusSubscription? Status { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? FirstBilledAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? NextBilledAt { get; set; }

    /// <summary>Billing period of the subscription at the time of activation.</summary>
    public TimePeriod? CurrentBillingPeriod { get; set; }

    /// <summary>Paddle ID of the transaction that activated the subscription, prefixed with txn_.</summary>
    public string? TransactionId { get; set; }
}
