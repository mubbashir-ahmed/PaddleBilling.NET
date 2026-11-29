namespace PaddleBilling.NET.Models;

/// <summary>SubscriptionItemCreateWithPriceAndProduct.</summary>
public sealed class SubscriptionItemCreateWithPriceAndProduct
{
    /// <summary>Quantity to bill for.</summary>
    public int? Quantity { get; set; }

    /// <summary>Price object for a non-catalog item to charge for. Include a product object to create a non-catalog product for this non-catalog price.</summary>
    public TransactionPriceCreateWithProduct? Price { get; set; }
}
