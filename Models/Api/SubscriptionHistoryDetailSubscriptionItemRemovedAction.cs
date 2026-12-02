using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionItemRemovedAction>))]
public enum SubscriptionHistoryDetailSubscriptionItemRemovedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>An item was removed from the subscription.</summary>
    [JsonStringEnumMemberName("subscription_item_removed")]
    SubscriptionItemRemoved,
}
