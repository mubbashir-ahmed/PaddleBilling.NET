using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription canceled simulations.</summary>
public sealed class SimulationConfigSubscriptionCancellationCreate : SimulationScenarioCreateConfig
{
    /// <summary>Configuration for subscription canceled simulations.</summary>
    public SimulationConfigSubscriptionCancellationConfigCreate? SubscriptionCancellation { get; set; }
}
