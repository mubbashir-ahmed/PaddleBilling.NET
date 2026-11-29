namespace PaddleBilling.NET.Models;

/// <summary>Calculated totals for a transaction preview, including discounts, tax, and currency conversion. Considered the source of truth for totals on a transaction preview.</summary>
public sealed class TransactionPreviewDetails
{
    /// <summary>List of tax rates applied to this transaction preview.</summary>
    public IReadOnlyList<TransactionPreviewDetailsTaxRatesUsedItem2>? TaxRatesUsed { get; set; }

    /// <summary>Breakdown of the total for a transaction preview. fee and earnings always return null for transaction previews.</summary>
    public TransactionTotals? Totals { get; set; }

    /// <summary>Information about line items for this transaction preview. Different from transaction preview items as they include totals calculated by Paddle. Considered the source of truth for line item totals.</summary>
    public IReadOnlyList<TransactionPreviewDetailsLineItemsItem>? LineItems { get; set; }
}
