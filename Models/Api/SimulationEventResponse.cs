namespace PaddleBilling.NET.Models;

/// <summary>Information about the response. Sent by the responding server for the notification setting.</summary>
public sealed class SimulationEventResponse
{
    /// <summary>Response body sent by the responding server. May be empty for success responses.</summary>
    public string? Body { get; set; }

    /// <summary>HTTP status code sent by the responding server.</summary>
    public decimal? StatusCode { get; set; }
}
