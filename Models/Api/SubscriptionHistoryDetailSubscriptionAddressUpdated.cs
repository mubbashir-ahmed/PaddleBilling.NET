namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_address_updated actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionAddressUpdated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionAddressUpdatedAction? Action { get; set; }

    /// <summary>Updated address against the subscription. This is what the address was changed to.</summary>
    public Address? Address { get; set; }
}
