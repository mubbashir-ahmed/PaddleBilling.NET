namespace PaddleBilling.NET.Models;

/// <summary>Configuration for this scenario simulation. Determines which granular flow is simulated and what entities are used to populate webhook payloads with.</summary>
public sealed class SimulationScenarioConfig
{
    /// <summary>Configuration for subscription canceled simulations.</summary>
    public SimulationConfigSubscriptionCancellation? SubscriptionCancellation { get; set; }

    /// <summary>Configuration for subscription creation simulations.</summary>
    public SimulationConfigSubscriptionCreation? SubscriptionCreation { get; set; }

    /// <summary>Configuration for subscription paused simulations.</summary>
    public SimulationConfigSubscriptionPause? SubscriptionPause { get; set; }

    /// <summary>Configuration for subscription renewed simulations.</summary>
    public SimulationConfigSubscriptionRenewal? SubscriptionRenewal { get; set; }

    /// <summary>Configuration for subscription resumed simulations.</summary>
    public SimulationConfigSubscriptionResume? SubscriptionResume { get; set; }
}
