namespace PaddleBilling.NET.Models;

/// <summary>Options to configure simulations based on the payment outcome.</summary>
public sealed class SimulationConfigOptionsPayment
{
    /// <summary>Determines which webhooks are sent based on the outcome of the payment. If omitted, defaults to success.</summary>
    public SimulationConfigOptionsPaymentPaymentOutcome? PaymentOutcome { get; set; }

    /// <summary>Determines which webhooks are sent based on what happens to the subscription when payment recovery attempts are exhausted. Only applies when payment_outcome is failed. If omitted, defaults to null.</summary>
    public SimulationConfigOptionsPaymentDunningExhaustedAction? DunningExhaustedAction { get; set; }
}
