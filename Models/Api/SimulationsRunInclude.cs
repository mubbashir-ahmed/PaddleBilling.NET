using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Related entities to include with a simulation run.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SimulationsRunInclude>))]
public enum SimulationsRunInclude
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Include an array of events related to this simulation run in the response.</summary>
    [JsonStringEnumMemberName("events")]
    Events,
}
