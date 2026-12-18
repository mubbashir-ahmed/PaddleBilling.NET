namespace PaddleBilling.NET.Models;

/// <summary>Adds a non-catalog price for an existing product to a subscription.</summary>
public sealed class SubscriptionItemCreateWithPrice : SubscriptionUpdateItem
{
    /// <summary>Quantity to bill for.</summary>
    public required int Quantity { get; set; }

    /// <summary>Price object for a non-catalog item to bill for. Include a product_id to relate this non-catalog price to an existing catalog price.</summary>
    public required TransactionPriceCreateWithProductId Price { get; set; }
}
