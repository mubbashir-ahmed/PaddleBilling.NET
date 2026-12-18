namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_item_removed actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionItemRemoved : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionItemRemovedAction? Action { get; set; }

    /// <summary>Price of the item that was removed from the subscription.</summary>
    public Price? Price { get; set; }

    /// <summary>Quantity of the item on the subscription after the removal. Always 0 since the item no longer exists on the subscription.</summary>
    public int? Quantity { get; set; }

    /// <summary>Summary of the quantity change. quantity_delta is negative, reflecting the amount removed.</summary>
    public SubscriptionHistoryItemUpdateSummary? UpdateSummary { get; set; }

    /// <summary>How Paddle calculated proration for the item removal.</summary>
    public SubscriptionUpdateProrationBillingMode? ProrationBillingMode { get; set; }

    /// <summary>How Paddle handled payment failure for the operation.</summary>
    public SubscriptionOnPaymentFailure? OnPaymentFailure { get; set; }

    /// <summary>Unique Paddle ID for this transaction entity, prefixed with txn_.</summary>
    public string? TransactionId { get; set; }
}
