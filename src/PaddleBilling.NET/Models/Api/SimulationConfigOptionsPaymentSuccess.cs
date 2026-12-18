using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Options for when the payment outcome is successful.</summary>
public sealed class SimulationConfigOptionsPaymentSuccess : SimulationConfigOptionsPaymentCreate
{
    /// <summary>Determines which webhooks are sent based on the outcome of the payment. If omitted, defaults to success.</summary>
    public SimulationConfigOptionsPaymentSuccessPaymentOutcome? PaymentOutcome { get; set; }
}
