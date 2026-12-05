using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of an API key rotation.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ApiKeyRotationStatus>))]
public enum ApiKeyRotationStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Rotation was created and the new secret was issued, but it hasn't been used yet. The current secret still works.</summary>
    [JsonStringEnumMemberName("pending")]
    Pending,

    /// <summary>The new secret was used and is now active. The old secret works until expires_at.</summary>
    [JsonStringEnumMemberName("completed")]
    Completed,

    /// <summary>Rotation was canceled or replaced by a newer rotation before the new secret was used.</summary>
    [JsonStringEnumMemberName("canceled")]
    Canceled,
}
