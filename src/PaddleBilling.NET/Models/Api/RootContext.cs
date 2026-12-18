namespace PaddleBilling.NET.Models;

/// <summary>Represents the API root entity, with information about the Paddle API and the caller making the request.</summary>
public sealed class RootContext
{
    /// <summary>Information about the Paddle API serving this request.</summary>
    public RootApi? Api { get; set; }

    /// <summary>Information about the caller making this request.</summary>
    public RootCaller? Caller { get; set; }
}
