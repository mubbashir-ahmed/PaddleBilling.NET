using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Options for when the payment is recovered from an existing payment method.</summary>
public sealed class SimulationConfigOptionsPaymentRecoveredExisting : SimulationConfigOptionsPaymentCreate
{
    /// <summary>Determines which webhooks are sent based on the outcome of the payment. If omitted, defaults to success.</summary>
    public SimulationConfigOptionsPaymentRecoveredExistingPaymentOutcome? PaymentOutcome { get; set; }
}
