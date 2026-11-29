using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription canceled simulations.</summary>
public sealed class SimulationConfigSubscriptionCancellationCreate
{
    /// <summary>Configuration for subscription canceled simulations.</summary>
    public SimulationConfigSubscriptionCancellationConfigCreate? SubscriptionCancellation { get; set; }

    /// <summary>subscription_creation</summary>
    public JsonElement? SubscriptionCreation { get; set; }

    /// <summary>subscription_pause</summary>
    public JsonElement? SubscriptionPause { get; set; }

    /// <summary>subscription_renewal</summary>
    public JsonElement? SubscriptionRenewal { get; set; }

    /// <summary>subscription_resume</summary>
    public JsonElement? SubscriptionResume { get; set; }
}
