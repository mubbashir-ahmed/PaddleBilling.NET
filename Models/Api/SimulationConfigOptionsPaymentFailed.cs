namespace PaddleBilling.NET.Models;

/// <summary>Options for when the payment outcome is failed.</summary>
public sealed class SimulationConfigOptionsPaymentFailed : SimulationConfigOptionsPaymentCreate
{
    /// <summary>Determines which webhooks are sent based on the outcome of the payment. If omitted, defaults to success.</summary>
    public SimulationConfigOptionsPaymentFailedPaymentOutcome? PaymentOutcome { get; set; }

    /// <summary>Determines which webhooks are sent based on what happens to the subscription when payment recovery attempts are exhausted. If omitted, defaults to subscription_canceled.</summary>
    public SimulationConfigOptionsPaymentFailedDunningExhaustedAction? DunningExhaustedAction { get; set; }
}
