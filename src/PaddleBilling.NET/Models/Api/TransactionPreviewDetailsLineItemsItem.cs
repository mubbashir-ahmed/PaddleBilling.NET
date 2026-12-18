namespace PaddleBilling.NET.Models;

/// <summary>Information about line items for this transaction preview. Different from transaction preview items as they include totals calculated by Paddle. Considered the source of truth for line item totals.</summary>
public sealed class TransactionPreviewDetailsLineItemsItem
{
    /// <summary>Unique Paddle ID for this price, prefixed with pri_.</summary>
    public string? PriceId { get; set; }

    /// <summary>Quantity of this transaction line item.</summary>
    public int? Quantity { get; set; }

    /// <summary>Rate used to calculate tax for this transaction line item.</summary>
    public string? TaxRate { get; set; }

    /// <summary>Breakdown of the charge for one unit in the lowest denomination of a currency (e.g. cents for USD).</summary>
    public Totals? UnitTotals { get; set; }

    /// <summary>Breakdown of a charge in the lowest denomination of a currency (e.g. cents for USD).</summary>
    public Totals? Totals { get; set; }

    /// <summary>Related product entity for this transaction line item price.</summary>
    public ProductPreview? Product { get; set; }

    /// <summary>How proration was calculated for this item. Populated when a transaction is created from a subscription change, where proration_billing_mode was prorated_immediately or prorated_next_billing_period. Set automatically by Paddle.</summary>
    public TransactionItemProration? Proration { get; set; }
}
