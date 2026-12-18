using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this simulation run log.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationEventStatus>))]
public enum SimulationEventStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Simulation run log is pending. Paddle hasn't yet tried to deliver the simulated event.</summary>
    [JsonStringEnumMemberName("pending")]
    Pending,

    /// <summary>Simulation run log was successful. Paddle delivered the simulated event successfully.</summary>
    [JsonStringEnumMemberName("success")]
    Success,

    /// <summary>Simulation run log failed. Paddle tried to deliver the simulated event, but it failed. If response object is null, no response received from your server. Check your notification setting endpoint configuration.</summary>
    [JsonStringEnumMemberName("failed")]
    Failed,

    /// <summary>Simulation run log aborted. Paddle could not attempt delivery of the simulated event.</summary>
    [JsonStringEnumMemberName("aborted")]
    Aborted,
}
