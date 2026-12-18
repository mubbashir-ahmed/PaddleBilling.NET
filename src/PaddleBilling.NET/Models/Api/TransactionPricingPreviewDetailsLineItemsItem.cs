namespace PaddleBilling.NET.Models;

/// <summary>Information about line items for this preview. Includes totals calculated by Paddle. Considered the source of truth for line item totals.</summary>
public sealed class TransactionPricingPreviewDetailsLineItemsItem
{
    /// <summary>Related price entity for this preview line item.</summary>
    public Price? Price { get; set; }

    /// <summary>Quantity of this preview line item.</summary>
    public int? Quantity { get; set; }

    /// <summary>Rate used to calculate tax for this preview line item.</summary>
    public string? TaxRate { get; set; }

    /// <summary>Breakdown of the charge for one unit in the lowest denomination of a currency (e.g. cents for USD).</summary>
    public Totals? UnitTotals { get; set; }

    /// <summary>Breakdown of the charge for one unit in the format of a given currency.</summary>
    public Totals? FormattedUnitTotals { get; set; }

    /// <summary>Breakdown of a charge in the lowest denomination of a currency (e.g. cents for USD).</summary>
    public Totals? Totals { get; set; }

    /// <summary>The financial breakdown of a charge in the format of a given currency.</summary>
    public Totals? FormattedTotals { get; set; }

    /// <summary>Related product entity for this preview line item price.</summary>
    public Product? Product { get; set; }

    /// <summary>Discounts applied to this line item.</summary>
    public IReadOnlyList<TransactionPricingPreviewDetailsLineItemsItemDiscountsItem>? Discounts { get; set; }
}
