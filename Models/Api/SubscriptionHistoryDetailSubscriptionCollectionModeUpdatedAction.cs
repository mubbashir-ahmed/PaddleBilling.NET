using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionCollectionModeUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionCollectionModeUpdatedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>How the subscription is collected, automatically or manually, was changed.</summary>
    [JsonStringEnumMemberName("subscription_collection_mode_updated")]
    SubscriptionCollectionModeUpdated,
}
