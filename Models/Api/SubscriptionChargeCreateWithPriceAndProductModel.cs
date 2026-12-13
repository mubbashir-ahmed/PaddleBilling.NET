namespace PaddleBilling.NET.Models;

/// <summary>Add a non-catalog price for a non-catalog product in your catalog to a subscription. In this case, the product and price that you're billing for are specific to this transaction.</summary>
public sealed class SubscriptionChargeCreateWithPriceAndProductModel : SubscriptionChargeItem
{
    /// <summary>Quantity to bill for.</summary>
    public required int Quantity { get; set; }

    /// <summary>Price object for a non-catalog item to charge for. Include a product object to create a non-catalog product for this non-catalog price.</summary>
    public required SubscriptionChargeCreateWithPriceAndProductPrice Price { get; set; }
}
