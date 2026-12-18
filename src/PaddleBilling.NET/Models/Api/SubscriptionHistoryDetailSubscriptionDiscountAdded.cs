namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_discount_added actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionDiscountAdded : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionDiscountAddedAction? Action { get; set; }

    /// <summary>Discount added to the subscription.</summary>
    public SubscriptionHistoryDiscount? Discount { get; set; }
}
