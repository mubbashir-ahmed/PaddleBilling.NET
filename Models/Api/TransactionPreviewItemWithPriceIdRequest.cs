namespace PaddleBilling.NET.Models;

/// <summary>Add a catalog item to a transaction. In this case, the product and price that you're billing for exist in your product catalog in Paddle.</summary>
public sealed class TransactionPreviewItemWithPriceIdRequest : TransactionPreviewItemRequest
{
    /// <summary>Quantity of this item on the transaction.</summary>
    public int? Quantity { get; set; }

    /// <summary>Whether this item should be included in totals for this transaction preview. Typically used to exclude one-time charges from calculations.</summary>
    public bool? IncludeInTotals { get; set; }

    /// <summary>How proration was calculated for this item. Populated when a transaction is created from a subscription change, where proration_billing_mode was prorated_immediately or prorated_next_billing_period. Set automatically by Paddle.</summary>
    public TransactionItemProration? Proration { get; set; }

    /// <summary>Paddle ID of an existing catalog price to preview charging for, prefixed with pri_.</summary>
    public string? PriceId { get; set; }
}
