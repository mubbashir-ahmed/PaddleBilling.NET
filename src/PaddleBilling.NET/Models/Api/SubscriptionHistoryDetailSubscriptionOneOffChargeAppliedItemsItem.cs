namespace PaddleBilling.NET.Models;

/// <summary>Represents a change to an item on the subscription at the time of a history entry.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionOneOffChargeAppliedItemsItem
{
    /// <summary>Price on the subscription.</summary>
    public Price? Price { get; set; }

    /// <summary>Quantity of the item on the subscription at the time of the history entry.</summary>
    public int? Quantity { get; set; }
}
