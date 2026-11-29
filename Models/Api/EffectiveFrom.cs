using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>When this subscription change should take effect from. Defaults to next_billing_period, which creates a scheduled_change to apply the subscription change at the end of the billing period.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<EffectiveFrom>))]
public enum EffectiveFrom
{
    /// <summary>Takes effect on the next billing period.</summary>
    [JsonStringEnumMemberName("next_billing_period")]
    NextBillingPeriod,

    /// <summary>Takes effect immediately.</summary>
    [JsonStringEnumMemberName("immediately")]
    Immediately,
}
