using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SimulationConfigSubscriptionPauseOptionsEffectiveFrom.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationConfigSubscriptionPauseOptionsEffectiveFrom>))]
public enum SimulationConfigSubscriptionPauseOptionsEffectiveFrom
{
    /// <summary>Simulates as if the subscription pauses at the start of next billing period.</summary>
    [JsonStringEnumMemberName("next_billing_period")]
    NextBillingPeriod,

    /// <summary>Simulates as if the subscription pauses immediately.</summary>
    [JsonStringEnumMemberName("immediately")]
    Immediately,
}
