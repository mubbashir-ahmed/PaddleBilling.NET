using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SimulationConfigOptionsPaymentFailedPaymentOutcome.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationConfigOptionsPaymentFailedPaymentOutcome>))]
public enum SimulationConfigOptionsPaymentFailedPaymentOutcome
{
    /// <summary>Simulates as if the payment for the subscription is unsuccessful after all payment recovery attempts are exhausted.</summary>
    [JsonStringEnumMemberName("failed")]
    Failed,
}
