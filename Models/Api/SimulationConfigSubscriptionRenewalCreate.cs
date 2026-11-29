using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription renewed simulations.</summary>
public sealed class SimulationConfigSubscriptionRenewalCreate
{
    /// <summary>Configuration for subscription renewed simulations.</summary>
    public SimulationConfigSubscriptionRenewalCreateSubscriptionRenewal? SubscriptionRenewal { get; set; }

    /// <summary>subscription_cancellation</summary>
    public JsonElement? SubscriptionCancellation { get; set; }

    /// <summary>subscription_creation</summary>
    public JsonElement? SubscriptionCreation { get; set; }

    /// <summary>subscription_pause</summary>
    public JsonElement? SubscriptionPause { get; set; }

    /// <summary>subscription_resume</summary>
    public JsonElement? SubscriptionResume { get; set; }
}
