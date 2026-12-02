namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_discount_expired actions. Recorded when a discount is no longer eligible — for example, when the maximum number of billing periods for the discount has been reached.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionDiscountExpired : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionDiscountExpiredAction? Action { get; set; }

    /// <summary>Discount that expired on the subscription. ends_at reflects when the discount stopped being effective on the subscription. This is the discount that was removed.</summary>
    public SubscriptionHistoryDiscount? Discount { get; set; }
}
