using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Value of <see cref="SimulationConfigOptionsPayment.DunningExhaustedAction"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationConfigOptionsPaymentDunningExhaustedAction>))]
public enum SimulationConfigOptionsPaymentDunningExhaustedAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Simulates as if the subscription is paused after all payment recovery attempts are exhausted.</summary>
    [JsonStringEnumMemberName("subscription_paused")]
    SubscriptionPaused,

    /// <summary>Simulates as if the subscription is paused after all payment recovery attempts are exhausted.</summary>
    [JsonStringEnumMemberName("subscription_canceled")]
    SubscriptionCanceled,
}
