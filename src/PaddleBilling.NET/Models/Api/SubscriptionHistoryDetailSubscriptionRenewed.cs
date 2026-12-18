namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_renewed actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionRenewed : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionRenewedAction? Action { get; set; }

    /// <summary>RFC 3339 datetime string of when the subscription was next scheduled to be billed after this renewal.</summary>
    public DateTimeOffset? NextBilledAt { get; set; }

    /// <summary>Billing period of the subscription after renewal.</summary>
    public TimePeriod? CurrentBillingPeriod { get; set; }

    /// <summary>Paddle ID of the transaction created for this renewal, prefixed with txn_.</summary>
    public string? TransactionId { get; set; }
}
