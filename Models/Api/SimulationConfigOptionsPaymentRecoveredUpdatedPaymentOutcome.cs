using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Value of <see cref="SimulationConfigOptionsPaymentRecoveredUpdated.PaymentOutcome"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationConfigOptionsPaymentRecoveredUpdatedPaymentOutcome>))]
public enum SimulationConfigOptionsPaymentRecoveredUpdatedPaymentOutcome
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Simulates as if the payment for the subscription fails initially and the customer updates their payment method to successfully pay.</summary>
    [JsonStringEnumMemberName("recovered_updated_payment_method")]
    RecoveredUpdatedPaymentMethod,
}
