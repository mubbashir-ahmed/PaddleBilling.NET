using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SimulationConfigOptionsPaymentRecoveredUpdatedPaymentOutcome.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationConfigOptionsPaymentRecoveredUpdatedPaymentOutcome>))]
public enum SimulationConfigOptionsPaymentRecoveredUpdatedPaymentOutcome
{
    /// <summary>Simulates as if the payment for the subscription fails initially and the customer updates their payment method to successfully pay.</summary>
    [JsonStringEnumMemberName("recovered_updated_payment_method")]
    RecoveredUpdatedPaymentMethod,
}
