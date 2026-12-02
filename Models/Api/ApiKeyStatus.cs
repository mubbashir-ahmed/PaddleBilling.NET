using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of an API key.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ApiKeyStatus>))]
public enum ApiKeyStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>API key is active and can be used to authenticate requests.</summary>
    [JsonStringEnumMemberName("active")]
    Active,

    /// <summary>API key has passed its expiry date and can no longer be used.</summary>
    [JsonStringEnumMemberName("expired")]
    Expired,

    /// <summary>API key was revoked and can no longer be used.</summary>
    [JsonStringEnumMemberName("revoked")]
    Revoked,
}
