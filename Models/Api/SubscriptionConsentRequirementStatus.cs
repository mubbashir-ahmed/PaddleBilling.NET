using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this consent requirement.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionConsentRequirementStatus>))]
public enum SubscriptionConsentRequirementStatus
{
    /// <summary>Consent not yet granted. Subscription is canceled on next renewal.</summary>
    [JsonStringEnumMemberName("pending")]
    Pending,

    /// <summary>Consent granted. Subscription renews normally.</summary>
    [JsonStringEnumMemberName("granted")]
    Granted,

    /// <summary>Consent voided. Consent requirement is no longer applicable, either because the consent is no longer required, or another consent requirement has replaced it.</summary>
    [JsonStringEnumMemberName("voided")]
    Voided,
}
