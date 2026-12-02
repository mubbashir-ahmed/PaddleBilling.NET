namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="TransactionPreview.Items"/>.</summary>
public sealed class TransactionPreviewItemsItem
{
    /// <summary>Quantity of this item on the transaction.</summary>
    public int? Quantity { get; set; }

    /// <summary>Whether this item should be included in totals for this transaction preview. Typically used to exclude one-time charges from calculations.</summary>
    public bool? IncludeInTotals { get; set; }

    /// <summary>How proration was calculated for this item. Populated when a transaction is created from a subscription change, where proration_billing_mode was prorated_immediately or prorated_next_billing_period. Set automatically by Paddle.</summary>
    public TransactionItemProration? Proration { get; set; }

    /// <summary>Represents a price preview entity.</summary>
    public PricePreview? Price { get; set; }
}
