using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Environment that the API is serving the request in.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<RootEnvironment>))]
public enum RootEnvironment
{
    /// <summary>Live production environment.</summary>
    [JsonStringEnumMemberName("production")]
    Production,

    /// <summary>Sandbox testing environment.</summary>
    [JsonStringEnumMemberName("sandbox")]
    Sandbox,
}
