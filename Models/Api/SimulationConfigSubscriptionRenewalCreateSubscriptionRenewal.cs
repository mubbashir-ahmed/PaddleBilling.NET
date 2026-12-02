using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Configuration for subscription renewed simulations.</summary>
public sealed class SimulationConfigSubscriptionRenewalCreateSubscriptionRenewal
{
    /// <summary>Adds details of existing Paddle entities to webhook payloads sent in the simulation.</summary>
    public SimulationConfigSubscriptionRenewalCreateSubscriptionRenewalEntities? Entities { get; set; }

    /// <summary>Options that determine which webhooks are sent as part of a simulation.</summary>
    public SimulationConfigOptionsPaymentCreate? Options { get; set; }
}
