using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Options for when the payment is recovered from an existing payment method.</summary>
public sealed class SimulationConfigOptionsPaymentRecoveredExisting
{
    /// <summary>Determines which webhooks are sent based on the outcome of the payment. If omitted, defaults to success.</summary>
    public SimulationConfigOptionsPaymentRecoveredExistingPaymentOutcome? PaymentOutcome { get; set; }

    /// <summary>Determines which webhooks are sent based on what happens to the subscription when payment recovery attempts are exhausted. Only applies when payment_outcome is failed. If omitted, defaults to null.</summary>
    public JsonElement? DunningExhaustedAction { get; set; }
}
