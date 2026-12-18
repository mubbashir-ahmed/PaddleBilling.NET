using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this simulation run.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationRunStatus>))]
public enum SimulationRunStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Simulation run is pending. Paddle is sending events that are part of this simulation.</summary>
    [JsonStringEnumMemberName("pending")]
    Pending,

    /// <summary>Simulation run is completed. Paddle attempted to send events that are part of this simulation.</summary>
    [JsonStringEnumMemberName("completed")]
    Completed,

    /// <summary>Simulation run is canceled. Simulation run was canceled before all events were sent.</summary>
    [JsonStringEnumMemberName("canceled")]
    Canceled,
}
