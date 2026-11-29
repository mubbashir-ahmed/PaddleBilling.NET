using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SimulationConfigOptionsPaymentFailedDunningExhaustedAction.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationConfigOptionsPaymentFailedDunningExhaustedAction>))]
public enum SimulationConfigOptionsPaymentFailedDunningExhaustedAction
{
    /// <summary>Simulates as if the subscription is paused after all payment recovery attempts are exhausted.</summary>
    [JsonStringEnumMemberName("subscription_paused")]
    SubscriptionPaused,

    /// <summary>Simulates as if the subscription is paused after all payment recovery attempts are exhausted.</summary>
    [JsonStringEnumMemberName("subscription_canceled")]
    SubscriptionCanceled,
}
