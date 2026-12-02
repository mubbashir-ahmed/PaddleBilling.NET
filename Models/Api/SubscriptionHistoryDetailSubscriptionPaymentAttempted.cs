namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_payment_attempted actions. Recorded when a payment attempt fails for an operation that attempts a payment, like a subscription update or one-time charge. Successful payment outcomes are captured by the relevant action, like subscription_item_added, subscription_one_off_charge_applied, or subscription_activated.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionPaymentAttempted : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionPaymentAttemptedAction? Action { get; set; }

    /// <summary>Operation that resulted in the failed payment attempt. Use the related transaction ID to get the full details of the attempted change.</summary>
    public SubscriptionHistoryPaymentAttemptedOperation? Operation { get; set; }

    /// <summary>Paddle ID of the failed transaction, prefixed with txn_.</summary>
    public string? TransactionId { get; set; }
}
