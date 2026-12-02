namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_past_due actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionPastDue : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionPastDueAction? Action { get; set; }

    /// <summary>The status of the subscription after becoming past due.</summary>
    public StatusSubscription? Status { get; set; }

    /// <summary>Paddle ID of the failed transaction, prefixed with txn_.</summary>
    public string? TransactionId { get; set; }
}
