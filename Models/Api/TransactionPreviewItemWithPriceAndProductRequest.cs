namespace PaddleBilling.NET.Models;

/// <summary>Add a non-catalog price for a non-catalog product in your catalog to a transaction. In this case, the product and price that you're billing for are specific to this transaction.</summary>
public sealed class TransactionPreviewItemWithPriceAndProductRequest : TransactionPreviewItemRequest
{
    /// <summary>Quantity of this item on the transaction.</summary>
    public required int Quantity { get; set; }

    /// <summary>Whether this item should be included in totals for this transaction preview. Typically used to exclude one-time charges from calculations.</summary>
    public bool? IncludeInTotals { get; set; }

    /// <summary>Price object for a non-catalog item to preview charging for. Include a product object to create a non-catalog product for this non-catalog price.</summary>
    public required TransactionPriceCreateWithProduct Price { get; set; }
}
