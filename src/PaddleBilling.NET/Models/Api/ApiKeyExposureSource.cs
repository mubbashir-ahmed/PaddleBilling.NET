using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Where an API key exposure was found.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ApiKeyExposureSource>))]
public enum ApiKeyExposureSource
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>API key found exposed on GitHub.</summary>
    [JsonStringEnumMemberName("github")]
    GitHub,
}
