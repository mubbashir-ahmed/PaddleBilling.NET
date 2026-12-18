using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether the marketing consent checkbox is shown at checkout.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<AudienceOptIn>))]
public enum AudienceOptIn
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Don't show the marketing consent checkbox at checkout.</summary>
    [JsonStringEnumMemberName("never")]
    Never,

    /// <summary>Show the marketing consent checkbox at checkout, unchecked by default.</summary>
    [JsonStringEnumMemberName("choice")]
    Choice,
}
