using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SimulationConfigOptionsPaymentRecoveredExistingPaymentOutcome.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationConfigOptionsPaymentRecoveredExistingPaymentOutcome>))]
public enum SimulationConfigOptionsPaymentRecoveredExistingPaymentOutcome
{
    /// <summary>Simulates as if the payment for the subscription fails initially and the payment is recovered when retrying the existing payment method.</summary>
    [JsonStringEnumMemberName("recovered_existing_payment_method")]
    RecoveredExistingPaymentMethod,
}
