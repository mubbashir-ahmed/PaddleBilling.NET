using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a simulation entity for a single event when updating.</summary>
public sealed class SimulationStandardEventsUpdate : SimulationUpdate
{
    /// <summary>Paddle ID of the notification setting where this simulation is sent, prefixed with ntfset_.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? NotificationSettingId { get; set; }

    /// <summary>Name of this simulation.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Name { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<Status>? Status { get; set; }

    /// <summary>Single event sent for this simulation, in the format entity.event_type.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<EventTypeName>? Type { get; set; }

    /// <summary>Simulation payload. A JSON object that matches the schema for an event type.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<JsonElement>? Payload { get; set; }
}
