namespace PaddleBilling.NET.Models;

/// <summary>Add a catalog item to a subscription. In this case, the product and price that you're billing for exist in your product catalog in Paddle.</summary>
public sealed class SubscriptionItemCreateWithPriceIdModel : SubscriptionChargeItem
{
    /// <summary>Quantity to bill for.</summary>
    public required int Quantity { get; set; }

    /// <summary>Paddle ID of an an existing catalog price to bill for.</summary>
    public required string PriceId { get; set; }
}
