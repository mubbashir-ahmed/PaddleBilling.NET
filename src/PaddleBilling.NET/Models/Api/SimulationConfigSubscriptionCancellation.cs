namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription canceled simulations.</summary>
public sealed class SimulationConfigSubscriptionCancellation
{
    /// <summary>Adds details of existing Paddle entities to webhook payloads sent in the simulation.</summary>
    public SimulationConfigSubscriptionCancellationEntities? Entities { get; set; }

    /// <summary>Options that determine which webhooks are sent as part of a simulation.</summary>
    public SimulationConfigSubscriptionCancellationOptions? Options { get; set; }
}
