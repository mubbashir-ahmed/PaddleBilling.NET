using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Risk level of an API key exposure.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ApiKeyExposureRiskLevel>))]
public enum ApiKeyExposureRiskLevel
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>API key exposed in a public repository. Automatically revoked.</summary>
    [JsonStringEnumMemberName("high")]
    High,

    /// <summary>API key exposed but inactive. No action needed.</summary>
    [JsonStringEnumMemberName("low")]
    Low,
}
