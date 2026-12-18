namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="SubscriptionTransactionIncludes.Items"/>.</summary>
public sealed class SubscriptionTransactionIncludesItemsItem
{
    /// <summary>Represents a price entity.</summary>
    public Price? Price { get; set; }

    /// <summary>Quantity of this item on the transaction.</summary>
    public int? Quantity { get; set; }

    /// <summary>How proration was calculated for this item. Populated when a transaction is created from a subscription change, where proration_billing_mode was prorated_immediately or prorated_next_billing_period. Set automatically by Paddle.</summary>
    public TransactionItemProration? Proration { get; set; }
}
