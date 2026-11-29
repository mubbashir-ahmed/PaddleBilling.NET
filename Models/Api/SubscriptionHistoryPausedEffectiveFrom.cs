using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>When the subscription pause took effect.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryPausedEffectiveFrom>))]
public enum SubscriptionHistoryPausedEffectiveFrom
{
    /// <summary>The subscription was paused immediately.</summary>
    [JsonStringEnumMemberName("immediately")]
    Immediately,

    /// <summary>The subscription was scheduled to pause at the next billing period.</summary>
    [JsonStringEnumMemberName("next_billing_period")]
    NextBillingPeriod,
}
