using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of simulation.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationKind>))]
public enum SimulationKind
{
    /// <summary>Paddle simulates a single event.</summary>
    [JsonStringEnumMemberName("single_event")]
    SingleEvent,

    /// <summary>Paddle simulates a predefined series of events for a scenario, like all events created when a subscription renews.</summary>
    [JsonStringEnumMemberName("scenario")]
    Scenario,
}
