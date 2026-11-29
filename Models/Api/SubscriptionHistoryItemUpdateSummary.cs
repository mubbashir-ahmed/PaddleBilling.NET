namespace PaddleBilling.NET.Models;

/// <summary>Summary of a quantitative change to an item on a subscription, including the direction and magnitude of the change.</summary>
public sealed class SubscriptionHistoryItemUpdateSummary
{
    /// <summary>Signed change in quantity. Positive when the quantity increased (or an item was added), negative when the quantity decreased (or an item was removed).</summary>
    public int? QuantityDelta { get; set; }
}
