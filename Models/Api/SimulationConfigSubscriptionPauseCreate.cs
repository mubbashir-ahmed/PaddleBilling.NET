using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription paused simulations.</summary>
public sealed class SimulationConfigSubscriptionPauseCreate
{
    /// <summary>Configuration for subscription paused simulations.</summary>
    public SimulationConfigSubscriptionPauseConfigCreate? SubscriptionPause { get; set; }

    /// <summary>subscription_cancellation</summary>
    public JsonElement? SubscriptionCancellation { get; set; }

    /// <summary>subscription_creation</summary>
    public JsonElement? SubscriptionCreation { get; set; }

    /// <summary>subscription_renewal</summary>
    public JsonElement? SubscriptionRenewal { get; set; }

    /// <summary>subscription_resume</summary>
    public JsonElement? SubscriptionResume { get; set; }
}
