namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription paused simulations.</summary>
public sealed class SimulationConfigSubscriptionPause
{
    /// <summary>Adds details of existing Paddle entities to webhook payloads sent in the simulation.</summary>
    public SimulationConfigSubscriptionPauseEntities? Entities { get; set; }

    /// <summary>Options that determine which webhooks are sent as part of a simulation.</summary>
    public SimulationConfigSubscriptionPauseOptions? Options { get; set; }
}
