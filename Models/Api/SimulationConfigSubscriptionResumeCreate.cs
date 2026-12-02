using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription resumed simulations.</summary>
public sealed class SimulationConfigSubscriptionResumeCreate : SimulationScenarioCreateConfig
{
    /// <summary>Configuration for subscription resumed simulations.</summary>
    public SimulationConfigSubscriptionResumeCreateSubscriptionResume? SubscriptionResume { get; set; }
}
