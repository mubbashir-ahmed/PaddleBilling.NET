namespace PaddleBilling.NET.Models;

/// <summary>Details of the discount applied to this subscription.</summary>
public sealed class SubscriptionDiscount
{
    /// <summary>Unique Paddle ID for this discount, prefixed with dsc_.</summary>
    public string? Id { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? StartsAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? EndsAt { get; set; }

    /// <summary>Whether this discount applies for multiple billing periods.</summary>
    public SubscriptionDiscountType? Type { get; set; }
}
