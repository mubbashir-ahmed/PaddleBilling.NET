using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Environment that the API is serving the request in.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<RootEnvironment>))]
public enum RootEnvironment
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Live production environment.</summary>
    [JsonStringEnumMemberName("production")]
    Production,

    /// <summary>Sandbox testing environment.</summary>
    [JsonStringEnumMemberName("sandbox")]
    Sandbox,
}
