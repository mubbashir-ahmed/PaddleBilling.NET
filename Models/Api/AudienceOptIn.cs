using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether the marketing consent checkbox is shown at checkout.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<AudienceOptIn>))]
public enum AudienceOptIn
{
    /// <summary>Don't show the marketing consent checkbox at checkout.</summary>
    [JsonStringEnumMemberName("never")]
    Never,

    /// <summary>Show the marketing consent checkbox at checkout, unchecked by default.</summary>
    [JsonStringEnumMemberName("choice")]
    Choice,
}
