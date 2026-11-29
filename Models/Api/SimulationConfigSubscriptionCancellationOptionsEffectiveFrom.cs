using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SimulationConfigSubscriptionCancellationOptionsEffectiveFrom.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationConfigSubscriptionCancellationOptionsEffectiveFrom>))]
public enum SimulationConfigSubscriptionCancellationOptionsEffectiveFrom
{
    /// <summary>Simulates as if the subscription cancels at the start of next billing period.</summary>
    [JsonStringEnumMemberName("next_billing_period")]
    NextBillingPeriod,

    /// <summary>Simulates as if the subscription cancels immediately.</summary>
    [JsonStringEnumMemberName("immediately")]
    Immediately,
}
