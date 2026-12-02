namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="SubscriptionNextTransactionAdjustmentsItem.Items"/>.</summary>
public sealed class SubscriptionNextTransactionAdjustmentsItemItemsItem
{
    /// <summary>Paddle ID for the transaction item that this adjustment item relates to, prefixed with txnitm_.</summary>
    public string? ItemId { get; set; }

    /// <summary>Type of adjustment for this transaction item. tax adjustments are automatically created by Paddle. Include amount when creating a partial adjustment.</summary>
    public AdjustmentItemType? Type { get; set; }

    /// <summary>Amount adjusted for this transaction item. Required when item type is partial.</summary>
    public string? Amount { get; set; }

    /// <summary>How proration was calculated for this item. Populated when a transaction is created from a subscription change, where proration_billing_mode was prorated_immediately or prorated_next_billing_period. Set automatically by Paddle.</summary>
    public TransactionItemProration? Proration { get; set; }

    /// <summary>Breakdown of the total for an adjustment item.</summary>
    public AdjustmentItemTotals? Totals { get; set; }
}
