using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Action Paddle took because of an API key exposure.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ApiKeyExposureAction>))]
public enum ApiKeyExposureAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Paddle automatically revoked the API key.</summary>
    [JsonStringEnumMemberName("revoked")]
    Revoked,

    /// <summary>Paddle took no action. Exposure should still be assessed, cleaned, and acted upon where needed.</summary>
    [JsonStringEnumMemberName("none")]
    None,
}
