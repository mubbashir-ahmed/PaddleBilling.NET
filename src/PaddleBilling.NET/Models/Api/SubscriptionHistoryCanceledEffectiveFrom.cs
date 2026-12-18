using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>When the subscription cancellation took effect.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionHistoryCanceledEffectiveFrom>))]
public enum SubscriptionHistoryCanceledEffectiveFrom
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>The subscription was canceled immediately.</summary>
    [JsonStringEnumMemberName("immediately")]
    Immediately,

    /// <summary>The subscription was scheduled to cancel at the next billing period.</summary>
    [JsonStringEnumMemberName("next_billing_period")]
    NextBillingPeriod,
}
