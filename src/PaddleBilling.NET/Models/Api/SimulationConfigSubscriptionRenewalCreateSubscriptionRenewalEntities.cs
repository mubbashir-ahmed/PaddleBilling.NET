namespace PaddleBilling.NET.Models;

/// <summary>Adds details of existing Paddle entities to webhook payloads sent in the simulation.</summary>
public sealed class SimulationConfigSubscriptionRenewalCreateSubscriptionRenewalEntities
{
    /// <summary>Unique Paddle ID for this subscription entity, prefixed with sub_.</summary>
    public string? SubscriptionId { get; set; }
}
