using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Options for when the payment is recovered from an updated payment method.</summary>
public sealed class SimulationConfigOptionsPaymentRecoveredUpdated : SimulationConfigOptionsPaymentCreate
{
    /// <summary>Determines which webhooks are sent based on the outcome of the payment. If omitted, defaults to success.</summary>
    public SimulationConfigOptionsPaymentRecoveredUpdatedPaymentOutcome? PaymentOutcome { get; set; }
}
