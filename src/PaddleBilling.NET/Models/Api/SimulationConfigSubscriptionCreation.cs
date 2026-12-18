namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription creation simulations.</summary>
public sealed class SimulationConfigSubscriptionCreation
{
    /// <summary>Adds details of existing Paddle entities to webhook payloads sent in the simulation.</summary>
    public SimulationConfigEntitiesSubscriptionCreation? Entities { get; set; }

    /// <summary>Options that determine which webhooks are sent as part of a simulation.</summary>
    public SimulationConfigSubscriptionCreationOptions? Options { get; set; }
}
