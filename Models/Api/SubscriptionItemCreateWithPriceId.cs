namespace PaddleBilling.NET.Models;

/// <summary>SubscriptionItemCreateWithPriceId.</summary>
public sealed class SubscriptionItemCreateWithPriceId
{
    /// <summary>Quantity to bill for.</summary>
    public int? Quantity { get; set; }

    /// <summary>Paddle ID of an an existing catalog price to bill for.</summary>
    public string? PriceId { get; set; }
}
