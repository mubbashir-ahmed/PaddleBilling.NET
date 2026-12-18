namespace PaddleBilling.NET.Models;

/// <summary>Represents an adjustment entity when previewing adjustments.</summary>
public sealed class SubscriptionNextTransactionAdjustmentsItem
{
    /// <summary>Paddle ID for this transaction entity that this adjustment relates to, prefixed with txn_.</summary>
    public string? TransactionId { get; set; }

    /// <summary>List of transaction items that this adjustment is for.</summary>
    public IReadOnlyList<SubscriptionNextTransactionAdjustmentsItemItemsItem>? Items { get; set; }

    /// <summary>Calculated totals for this adjustment.</summary>
    public AdjustmentTotals? Totals { get; set; }
}
