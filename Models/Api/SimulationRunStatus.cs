using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this simulation run.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationRunStatus>))]
public enum SimulationRunStatus
{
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
