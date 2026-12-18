using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionCustomDataUpdatedAction>))]
public enum SubscriptionHistoryDetailSubscriptionCustomDataUpdatedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>The custom data on the subscription was changed.</summary>
    [JsonStringEnumMemberName("subscription_custom_data_updated")]
    SubscriptionCustomDataUpdated,
}
