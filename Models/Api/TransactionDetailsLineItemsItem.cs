namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="TransactionDetails.LineItems"/>.</summary>
public sealed class TransactionDetailsLineItemsItem
{
    /// <summary>Paddle ID for the price related to this transaction line item, prefixed with pri_.</summary>
    public string? PriceId { get; set; }

    /// <summary>Quantity of this transaction line item.</summary>
    public int? Quantity { get; set; }

    /// <summary>How proration was calculated for this item. Populated when a transaction is created from a subscription change, where proration_billing_mode was prorated_immediately or prorated_next_billing_period. Set automatically by Paddle.</summary>
    public TransactionItemProration? Proration { get; set; }

    /// <summary>Rate used to calculate tax for this transaction line item.</summary>
    public string? TaxRate { get; set; }

    /// <summary>Breakdown of the charge for one unit in the lowest denomination of a currency (e.g. cents for USD).</summary>
    public Totals? UnitTotals { get; set; }

    /// <summary>Breakdown of a charge in the lowest denomination of a currency (e.g. cents for USD).</summary>
    public Totals? Totals { get; set; }

    /// <summary>Related product entity for this transaction line item price. Reflects the entity at the time it was added to the transaction.</summary>
    public Product? Product { get; set; }

    /// <summary>Unique Paddle ID for this transaction item, prefixed with txnitm_. Used when working with adjustments.</summary>
    public string? Id { get; set; }
}
