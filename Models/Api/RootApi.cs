namespace PaddleBilling.NET.Models;

/// <summary>Information about the Paddle API serving this request. Always present, even for requests without valid credentials.</summary>
public sealed class RootApi
{
    /// <summary>Human-readable name of the API.</summary>
    public string? Name { get; set; }

    /// <summary>Version of the API serving this request.</summary>
    public string? Version { get; set; }

    /// <summary>Environment that the API is serving the request in.</summary>
    public RootEnvironment? Environment { get; set; }

    /// <summary>Link to the API reference documentation.</summary>
    public string? DocumentationUrl { get; set; }
}
