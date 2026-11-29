namespace PaddleBilling.NET.Models;

/// <summary>Details of a discount on a subscription at the time of a history entry.</summary>
public sealed class SubscriptionHistoryDiscount
{
    /// <summary>Discount on the subscription.</summary>
    public Discount? Discount { get; set; }

    /// <summary>The type of discount.</summary>
    public SubscriptionHistoryDiscountType? Type { get; set; }

    /// <summary>RFC 3339 datetime string of when the discount is effective from on the subscription.</summary>
    public DateTimeOffset? StartsAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? EndsAt { get; set; }
}
