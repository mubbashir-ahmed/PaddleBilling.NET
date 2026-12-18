using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription paused simulations.</summary>
public sealed class SimulationConfigSubscriptionPauseCreate : SimulationScenarioCreateConfig
{
    /// <summary>Configuration for subscription paused simulations.</summary>
    public SimulationConfigSubscriptionPauseConfigCreate? SubscriptionPause { get; set; }
}
