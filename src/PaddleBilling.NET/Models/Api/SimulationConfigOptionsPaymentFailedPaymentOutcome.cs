using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Value of <see cref="SimulationConfigOptionsPaymentFailed.PaymentOutcome"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationConfigOptionsPaymentFailedPaymentOutcome>))]
public enum SimulationConfigOptionsPaymentFailedPaymentOutcome
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Simulates as if the payment for the subscription is unsuccessful after all payment recovery attempts are exhausted.</summary>
    [JsonStringEnumMemberName("failed")]
    Failed,
}
