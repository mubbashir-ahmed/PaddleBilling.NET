using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Scenario simulations play all events sent for a subscription lifecycle event.</summary>
public sealed class SimulationScenarioEventsModel
{
    /// <summary>Unique Paddle ID for this simulation, prefixed with ntfsim_.</summary>
    public string? Id { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    public Status? Status { get; set; }

    /// <summary>Paddle ID of the notification setting where this simulation is sent, prefixed with ntfset_.</summary>
    public string? NotificationSettingId { get; set; }

    /// <summary>Name of this simulation.</summary>
    public string? Name { get; set; }

    /// <summary>Scenario for this simulation. Scenario simulations play all events sent for a subscription lifecycle event.</summary>
    public SimulationScenarioEventsType? Type { get; set; }

    /// <summary>Simulation payload. null for scenarios.</summary>
    public JsonElement? Payload { get; set; }

    /// <summary>Configuration for this scenario simulation. Determines which granular flow is simulated and what entities are used to populate webhook payloads with.</summary>
    public SimulationScenarioConfig? Config { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? LastRunAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}
