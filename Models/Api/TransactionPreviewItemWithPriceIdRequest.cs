namespace PaddleBilling.NET.Models;

/// <summary>Add a catalog item to a transaction. In this case, the product and price that you're billing for exist in your product catalog in Paddle.</summary>
public sealed class TransactionPreviewItemWithPriceIdRequest : TransactionPreviewItemRequest
{
    /// <summary>Quantity of this item on the transaction.</summary>
    public required int Quantity { get; set; }

    /// <summary>Whether this item should be included in totals for this transaction preview. Typically used to exclude one-time charges from calculations.</summary>
    public bool? IncludeInTotals { get; set; }

    /// <summary>Paddle ID of an existing catalog price to preview charging for, prefixed with pri_.</summary>
    public required string PriceId { get; set; }
}
