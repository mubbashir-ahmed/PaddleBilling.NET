using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>When the subscription cancellation took effect.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionHistoryCanceledEffectiveFrom>))]
public enum SubscriptionHistoryCanceledEffectiveFrom
{
    /// <summary>The subscription was canceled immediately.</summary>
    [JsonStringEnumMemberName("immediately")]
    Immediately,

    /// <summary>The subscription was scheduled to cancel at the next billing period.</summary>
    [JsonStringEnumMemberName("next_billing_period")]
    NextBillingPeriod,
}
