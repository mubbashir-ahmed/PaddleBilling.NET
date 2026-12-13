using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a simulation entity for a single event when creating.</summary>
public sealed class SimulationStandardEventsCreate : SimulationCreate
{
    /// <summary>Paddle ID of the notification setting where this simulation is sent, prefixed with ntfset_.</summary>
    public required string NotificationSettingId { get; set; }

    /// <summary>Name of this simulation.</summary>
    public required string Name { get; set; }

    /// <summary>Single event sent for this simulation, in the format entity.event_type.</summary>
    public required EventTypeName Type { get; set; }

    /// <summary>Simulation payload. A JSON object that matches the schema for an event type.</summary>
    public JsonElement? Payload { get; set; }
}
