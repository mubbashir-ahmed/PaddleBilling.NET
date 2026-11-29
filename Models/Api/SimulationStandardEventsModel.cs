using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Single event simulations play a single event.</summary>
public sealed class SimulationStandardEventsModel
{
    /// <summary>Unique Paddle ID for this simulation, prefixed with ntfsim_.</summary>
    public string? Id { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    public Status? Status { get; set; }

    /// <summary>Paddle ID of the notification setting where this simulation is sent, prefixed with ntfset_.</summary>
    public string? NotificationSettingId { get; set; }

    /// <summary>Name of this simulation.</summary>
    public string? Name { get; set; }

    /// <summary>Single event sent for this simulation, in the format entity.event_type.</summary>
    public EventTypeName? Type { get; set; }

    /// <summary>Simulation payload. A JSON object that matches the schema for an event type.</summary>
    public JsonElement? Payload { get; set; }

    /// <summary>Configuration for scenario simulations. null for single events.</summary>
    public JsonElement? Config { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? LastRunAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}
