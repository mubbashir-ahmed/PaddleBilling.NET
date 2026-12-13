namespace PaddleBilling.NET.Models;

/// <summary>Adds a non-catalog price and product to a subscription.</summary>
public sealed class SubscriptionItemCreateWithPriceAndProduct : SubscriptionUpdateItem
{
    /// <summary>Quantity to bill for.</summary>
    public required int Quantity { get; set; }

    /// <summary>Price object for a non-catalog item to charge for. Include a product object to create a non-catalog product for this non-catalog price.</summary>
    public required TransactionPriceCreateWithProduct Price { get; set; }
}
