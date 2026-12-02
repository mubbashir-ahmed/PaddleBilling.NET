namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_item_added actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionItemAdded : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionItemAddedAction? Action { get; set; }

    /// <summary>Price of the item that was added to the subscription.</summary>
    public Price? Price { get; set; }

    /// <summary>Quantity of the item on the subscription after being added.</summary>
    public int? Quantity { get; set; }

    /// <summary>Summary of the quantity change. For a new item, quantity_delta matches the resulting quantity since the previous quantity was zero.</summary>
    public SubscriptionHistoryItemUpdateSummary? UpdateSummary { get; set; }

    /// <summary>How Paddle calculated proration for the item added.</summary>
    public SubscriptionUpdateProrationBillingMode? ProrationBillingMode { get; set; }

    /// <summary>How Paddle handled payment failure for the operation.</summary>
    public SubscriptionOnPaymentFailure? OnPaymentFailure { get; set; }

    /// <summary>Unique Paddle ID for this transaction entity, prefixed with txn_.</summary>
    public string? TransactionId { get; set; }
}
