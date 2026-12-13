namespace PaddleBilling.NET.Models;

/// <summary>Add a non-catalog price for an existing product in your catalog to a subscription. In this case, the product you're billing for is a catalog product, but you charge a specific price for it.</summary>
public sealed class SubscriptionChargeCreateWithPriceModel : SubscriptionChargeItem
{
    /// <summary>Quantity to bill for.</summary>
    public required int Quantity { get; set; }

    /// <summary>Price object for a non-catalog item to bill for. Include a product_id to relate this non-catalog price to an existing catalog price.</summary>
    public required SubscriptionChargeCreateWithPriceInternalPriceModel Price { get; set; }
}
