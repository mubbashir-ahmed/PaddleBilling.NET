namespace PaddleBilling.NET.Models;

/// <summary>Add a non-catalog price for an existing product in your catalog to a transaction. In this case, the product you're billing for is a catalog product, but you charge a specific price for it.</summary>
public sealed class TransactionItemCreateWithPrice : TransactionItemCreate
{
    /// <summary>Quantity of this item on the transaction.</summary>
    public required int Quantity { get; set; }

    /// <summary>Price object for a non-catalog item to charge for. Include a product_id to relate this non-catalog price to an existing catalog price.</summary>
    public required TransactionPriceCreateWithProductId Price { get; set; }
}
