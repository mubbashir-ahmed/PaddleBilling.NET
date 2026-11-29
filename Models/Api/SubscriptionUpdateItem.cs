namespace PaddleBilling.NET.Models;

/// <summary>SubscriptionUpdateItem.</summary>
public sealed class SubscriptionUpdateItem
{
    /// <summary>Paddle ID for the price to add to this subscription, prefixed with pri_.</summary>
    public string? PriceId { get; set; }

    /// <summary>Quantity of this item to add to the subscription. If updating an existing item and not changing the quantity, you may omit quantity.</summary>
    public decimal? Quantity { get; set; }
}
