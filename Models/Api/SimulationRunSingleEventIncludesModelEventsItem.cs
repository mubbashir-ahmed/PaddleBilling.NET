using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a simulation event.</summary>
public sealed class SimulationRunSingleEventIncludesModelEventsItem
{
    /// <summary>Unique Paddle ID for this simulation event, prefixed with ntfsimevt_.</summary>
    public string? Id { get; set; }

    /// <summary>Status of this simulation run log.</summary>
    public SimulationEventStatus? Status { get; set; }

    /// <summary>Type of event sent by Paddle, in the format entity.event_type.</summary>
    public EventTypeName? EventType { get; set; }

    /// <summary>Simulation payload. Pass a JSON object that matches the schema for an event type to simulate a custom payload. If omitted, Paddle populates with a demo example.</summary>
    public JsonElement? Payload { get; set; }

    /// <summary>Information about the request. Sent by Paddle as part of the simulation.</summary>
    public SimulationEventRequest? Request { get; set; }

    /// <summary>Information about the response. Sent by the responding server for the notification setting.</summary>
    public SimulationEventResponse? Response { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}
