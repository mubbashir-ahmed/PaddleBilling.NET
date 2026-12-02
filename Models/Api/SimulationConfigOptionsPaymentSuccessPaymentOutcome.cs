using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Value of <see cref="SimulationConfigOptionsPaymentSuccess.PaymentOutcome"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationConfigOptionsPaymentSuccessPaymentOutcome>))]
public enum SimulationConfigOptionsPaymentSuccessPaymentOutcome
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Simulates as if the payment for the subscription is successful.</summary>
    [JsonStringEnumMemberName("success")]
    Success,
}
