using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>What happened on the subscription.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryDetailSubscriptionRenewedAction>))]
public enum SubscriptionHistoryDetailSubscriptionRenewedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>The subscription renewed for a new billing period.</summary>
    [JsonStringEnumMemberName("subscription_renewed")]
    SubscriptionRenewed,
}
