using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of verification.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<VerificationType>))]
public enum VerificationType
{
    /// <summary>A verification created as part of account onboarding.</summary>
    [JsonStringEnumMemberName("onboarding")]
    Onboarding,

    /// <summary>A verification created for a domain review.</summary>
    [JsonStringEnumMemberName("domain")]
    Domain,
}
