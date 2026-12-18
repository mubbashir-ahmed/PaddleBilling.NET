using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of verification.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<VerificationType>))]
public enum VerificationType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>A verification created as part of account onboarding.</summary>
    [JsonStringEnumMemberName("onboarding")]
    Onboarding,

    /// <summary>A verification created for a domain review.</summary>
    [JsonStringEnumMemberName("domain")]
    Domain,
}
