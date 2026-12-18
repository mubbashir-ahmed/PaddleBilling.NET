using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription creation simulations.</summary>
public sealed class SimulationConfigSubscriptionCreationCreate : SimulationScenarioCreateConfig
{
    /// <summary>Configuration for subscription creation simulations.</summary>
    public SimulationConfigSubscriptionCreationCreateSubscriptionCreation? SubscriptionCreation { get; set; }
}
