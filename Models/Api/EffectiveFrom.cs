using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>When this subscription change should take effect from. Defaults to next_billing_period, which creates a scheduled_change to apply the subscription change at the end of the billing period.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<EffectiveFrom>))]
public enum EffectiveFrom
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Takes effect on the next billing period.</summary>
    [JsonStringEnumMemberName("next_billing_period")]
    NextBillingPeriod,

    /// <summary>Takes effect immediately.</summary>
    [JsonStringEnumMemberName("immediately")]
    Immediately,
}
