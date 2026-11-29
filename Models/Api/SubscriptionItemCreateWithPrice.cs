namespace PaddleBilling.NET.Models;

/// <summary>SubscriptionItemCreateWithPrice.</summary>
public sealed class SubscriptionItemCreateWithPrice
{
    /// <summary>Quantity to bill for.</summary>
    public int? Quantity { get; set; }

    /// <summary>Price object for a non-catalog item to bill for. Include a product_id to relate this non-catalog price to an existing catalog price.</summary>
    public TransactionPriceCreateWithProductId? Price { get; set; }
}
