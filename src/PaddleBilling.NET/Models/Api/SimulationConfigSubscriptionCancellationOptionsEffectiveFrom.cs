using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>When a simulated subscription cancellation takes effect.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationConfigSubscriptionCancellationOptionsEffectiveFrom>))]
public enum SimulationConfigSubscriptionCancellationOptionsEffectiveFrom
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Simulates as if the subscription cancels at the start of next billing period.</summary>
    [JsonStringEnumMemberName("next_billing_period")]
    NextBillingPeriod,

    /// <summary>Simulates as if the subscription cancels immediately.</summary>
    [JsonStringEnumMemberName("immediately")]
    Immediately,
}
