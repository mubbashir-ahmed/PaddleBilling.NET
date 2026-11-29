namespace PaddleBilling.NET.Models;

/// <summary>Calculated totals for a transaction, including proration, discounts, tax, and currency conversion. Considered the source of truth for totals on a transaction.</summary>
public sealed class TransactionDetails
{
    /// <summary>List of tax rates applied for this transaction.</summary>
    public IReadOnlyList<TransactionDetailsTaxRatesUsedItem2>? TaxRatesUsed { get; set; }

    /// <summary>Breakdown of the total for a transaction. These numbers can be negative when dealing with subscription updates that result in credit.</summary>
    public TransactionTotals? Totals { get; set; }

    /// <summary>Breakdown of the totals for a transaction after adjustments.</summary>
    public TransactionTotalsAdjusted? AdjustedTotals { get; set; }

    /// <summary>Breakdown of the payout total for a transaction. null until the transaction is completed. Returned in your payout currency.</summary>
    public TransactionPayoutTotals? PayoutTotals { get; set; }

    /// <summary>Breakdown of the payout total for a transaction after adjustments. null until the transaction is completed.</summary>
    public TransactionPayoutTotalsAdjusted? AdjustedPayoutTotals { get; set; }

    /// <summary>Information about line items for this transaction. Different from transaction items as they include totals calculated by Paddle. Considered the source of truth for line item totals.</summary>
    public IReadOnlyList<TransactionDetailsLineItemsItem>? LineItems { get; set; }
}
