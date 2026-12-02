using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of simulation.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationKind>))]
public enum SimulationKind
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Paddle simulates a single event.</summary>
    [JsonStringEnumMemberName("single_event")]
    SingleEvent,

    /// <summary>Paddle simulates a predefined series of events for a scenario, like all events created when a subscription renews.</summary>
    [JsonStringEnumMemberName("scenario")]
    Scenario,
}
