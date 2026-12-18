namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_discount_removed actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionDiscountRemoved : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionDiscountRemovedAction? Action { get; set; }

    /// <summary>Discount removed from the subscription.</summary>
    public SubscriptionHistoryDiscount? Discount { get; set; }
}
