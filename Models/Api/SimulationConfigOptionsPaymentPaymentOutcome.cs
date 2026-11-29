using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SimulationConfigOptionsPaymentPaymentOutcome.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationConfigOptionsPaymentPaymentOutcome>))]
public enum SimulationConfigOptionsPaymentPaymentOutcome
{
    /// <summary>Simulates as if the payment for the subscription is successful.</summary>
    [JsonStringEnumMemberName("success")]
    Success,

    /// <summary>Simulates as if the payment for the subscription fails initially and the payment is recovered when retrying the existing payment method.</summary>
    [JsonStringEnumMemberName("recovered_existing_payment_method")]
    RecoveredExistingPaymentMethod,

    /// <summary>Simulates as if the payment for the subscription fails initially and the customer updates their payment method to successfully pay.</summary>
    [JsonStringEnumMemberName("recovered_updated_payment_method")]
    RecoveredUpdatedPaymentMethod,

    /// <summary>Simulates as if the payment for the subscription is unsuccessful after all payment recovery attempts are exhausted.</summary>
    [JsonStringEnumMemberName("failed")]
    Failed,
}
