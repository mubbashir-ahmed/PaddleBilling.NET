using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription creation simulations.</summary>
public sealed class SimulationConfigSubscriptionCreationCreate
{
    /// <summary>Configuration for subscription creation simulations.</summary>
    public SimulationConfigSubscriptionCreationCreateSubscriptionCreation? SubscriptionCreation { get; set; }

    /// <summary>subscription_cancellation</summary>
    public JsonElement? SubscriptionCancellation { get; set; }

    /// <summary>subscription_pause</summary>
    public JsonElement? SubscriptionPause { get; set; }

    /// <summary>subscription_renewal</summary>
    public JsonElement? SubscriptionRenewal { get; set; }

    /// <summary>subscription_resume</summary>
    public JsonElement? SubscriptionResume { get; set; }
}
