using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SimulationConfigOptionsPaymentSuccessPaymentOutcome.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationConfigOptionsPaymentSuccessPaymentOutcome>))]
public enum SimulationConfigOptionsPaymentSuccessPaymentOutcome
{
    /// <summary>Simulates as if the payment for the subscription is successful.</summary>
    [JsonStringEnumMemberName("success")]
    Success,
}
