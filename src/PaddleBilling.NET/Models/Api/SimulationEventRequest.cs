namespace PaddleBilling.NET.Models;

/// <summary>Information about the request. Sent by Paddle as part of the simulation.</summary>
public sealed class SimulationEventRequest
{
    /// <summary>Request body sent by Paddle.</summary>
    public string? Body { get; set; }
}
