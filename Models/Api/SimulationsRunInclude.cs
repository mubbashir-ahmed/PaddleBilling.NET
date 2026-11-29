using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>SimulationsRunInclude.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SimulationsRunInclude>))]
public enum SimulationsRunInclude
{
    /// <summary>Include an array of events related to this simulation run in the response.</summary>
    [JsonStringEnumMemberName("events")]
    Events,
}
