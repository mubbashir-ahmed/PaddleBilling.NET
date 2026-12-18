namespace PaddleBilling.NET.Models;

/// <summary>Represents an adjustment entity.</summary>
public sealed class SubscriptionTransactionIncludesAdjustmentsItem
{
    /// <summary>Unique Paddle ID for this adjustment entity, prefixed with adj_.</summary>
    public string? Id { get; set; }

    /// <summary>How this adjustment impacts the related transaction.</summary>
    public AdjustmentAction? Action { get; set; }

    /// <summary>Type of adjustment. Use full to adjust the grand total for the related transaction. Include an items array when creating a partial adjustment. If omitted, defaults to partial.</summary>
    public AdjustmentType? Type { get; set; }

    /// <summary>Paddle ID of the transaction that this adjustment is for, prefixed with txn_.</summary>
    public string? TransactionId { get; set; }

    /// <summary>Unique Paddle ID for this subscription entity, prefixed with sub_.</summary>
    public string? SubscriptionId { get; set; }

    /// <summary>Paddle ID for the customer related to this adjustment, prefixed with ctm_. Set automatically by Paddle based on the customer_id of the related transaction.</summary>
    public string? CustomerId { get; set; }

    /// <summary>Why this adjustment was created. Appears in the Paddle dashboard. Retained for record-keeping purposes.</summary>
    public string? Reason { get; set; }

    /// <summary>Whether this adjustment was applied to the related customer's credit balance. Only returned for credit adjustments.</summary>
    public bool? CreditAppliedToBalance { get; set; }

    /// <summary>Three-letter ISO 4217 currency code for this adjustment. Set automatically by Paddle based on the currency_code of the related transaction.</summary>
    public CurrencyCode? CurrencyCode { get; set; }

    /// <summary>Status of this adjustment. Set automatically by Paddle. Most refunds for live accounts are created with the status of pending_approval until reviewed by Paddle, but some are automatically approved. For sandbox accounts, Paddle automatically approves refunds every ten minutes. Credit adjustments don't require approval from Paddle, so they're created as approved.</summary>
    public AdjustmentStatus? Status { get; set; }

    /// <summary>List of items on this adjustment. Required if type is not populated or set to partial.</summary>
    public IReadOnlyList<SubscriptionTransactionIncludesAdjustmentsItemItemsItem>? Items { get; set; }

    /// <summary>Breakdown of the total for an adjustment.</summary>
    public AdjustmentTotals? Totals { get; set; }

    /// <summary>Breakdown of how this adjustment affects your payout balance.</summary>
    public AdjustmentPayoutTotals? PayoutTotals { get; set; }

    /// <summary>Tax rates used to calculate tax, with the totals for each rate.</summary>
    public IReadOnlyList<SubscriptionTransactionIncludesAdjustmentsItemTaxRatesUsedItem>? TaxRatesUsed { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}
