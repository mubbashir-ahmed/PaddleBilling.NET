using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryDetailSubscriptionCollectionModeUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionCollectionModeUpdatedAction
{
    /// <summary>How the subscription is collected, automatically or manually, was changed.</summary>
    [JsonStringEnumMemberName("subscription_collection_mode_updated")]
    SubscriptionCollectionModeUpdated,
}
