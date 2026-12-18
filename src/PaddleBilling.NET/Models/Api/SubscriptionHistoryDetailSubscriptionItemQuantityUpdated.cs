namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_item_quantity_updated actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionItemQuantityUpdated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionItemQuantityUpdatedAction? Action { get; set; }

    /// <summary>Price of the item where the quantity was updated.</summary>
    public Price? Price { get; set; }

    /// <summary>Total quantity of the item on the subscription after the change.</summary>
    public int? Quantity { get; set; }

    /// <summary>Summary of the quantity change. quantity_delta is positive when the quantity increased, negative when it decreased.</summary>
    public SubscriptionHistoryItemUpdateSummary? UpdateSummary { get; set; }

    /// <summary>How Paddle calculated proration for the quantity change.</summary>
    public SubscriptionUpdateProrationBillingMode? ProrationBillingMode { get; set; }

    /// <summary>How Paddle handled payment failure for the operation.</summary>
    public SubscriptionOnPaymentFailure? OnPaymentFailure { get; set; }

    /// <summary>Unique Paddle ID for this transaction entity, prefixed with txn_.</summary>
    public string? TransactionId { get; set; }
}
