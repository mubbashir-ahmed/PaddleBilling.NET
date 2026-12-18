namespace PaddleBilling.NET.Models;

/// <summary>Details specific to subscription_collection_mode_updated actions.</summary>
public sealed class SubscriptionHistoryDetailSubscriptionCollectionModeUpdated : SubscriptionHistoryDetail
{
    /// <summary>What happened on the subscription.</summary>
    public SubscriptionHistoryDetailSubscriptionCollectionModeUpdatedAction? Action { get; set; }

    /// <summary>How payment is collected for this subscription. This is what the collection mode was changed to.</summary>
    public CollectionMode? CollectionMode { get; set; }
}
