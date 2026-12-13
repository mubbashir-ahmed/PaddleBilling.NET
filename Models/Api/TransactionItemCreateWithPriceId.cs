namespace PaddleBilling.NET.Models;

/// <summary>Add a catalog item to a transaction. In this case, the product and price that you're billing for exist in your product catalog in Paddle.</summary>
public sealed class TransactionItemCreateWithPriceId : TransactionItemCreate
{
    /// <summary>Quantity of this item on the transaction.</summary>
    public required int Quantity { get; set; }

    /// <summary>Paddle ID of an existing catalog price to add to this transaction, prefixed with pri_.</summary>
    public required string PriceId { get; set; }
}
