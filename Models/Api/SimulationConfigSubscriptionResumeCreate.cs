using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription resumed simulations.</summary>
public sealed class SimulationConfigSubscriptionResumeCreate
{
    /// <summary>Configuration for subscription resumed simulations.</summary>
    public SimulationConfigSubscriptionResumeCreateSubscriptionResume? SubscriptionResume { get; set; }

    /// <summary>subscription_cancellation</summary>
    public JsonElement? SubscriptionCancellation { get; set; }

    /// <summary>subscription_creation</summary>
    public JsonElement? SubscriptionCreation { get; set; }

    /// <summary>subscription_pause</summary>
    public JsonElement? SubscriptionPause { get; set; }

    /// <summary>subscription_renewal</summary>
    public JsonElement? SubscriptionRenewal { get; set; }
}
