namespace PaddleBilling.NET.Models;

/// <summary>Options that determine which webhooks are sent as part of a simulation.</summary>
public sealed class SimulationConfigSubscriptionCancellationOptionsCreate
{
    /// <summary>Determines which webhooks are sent based on when the subscription is paused or canceled. If omitted, defaults to immediately.</summary>
    public SimulationConfigSubscriptionCancellationOptionsEffectiveFrom? EffectiveFrom { get; set; }

    /// <summary>Whether a simulated subscription has a past due transaction (true) or not (false), which determines whether events occur for canceling past due transactions. If omitted, defaults to false.</summary>
    public bool? HasPastDueTransaction { get; set; }
}
