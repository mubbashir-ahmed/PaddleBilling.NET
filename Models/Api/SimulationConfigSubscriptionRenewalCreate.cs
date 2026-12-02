using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription renewed simulations.</summary>
public sealed class SimulationConfigSubscriptionRenewalCreate : SimulationScenarioCreateConfig
{
    /// <summary>Configuration for subscription renewed simulations.</summary>
    public SimulationConfigSubscriptionRenewalCreateSubscriptionRenewal? SubscriptionRenewal { get; set; }
}
