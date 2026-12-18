using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this consent requirement.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionConsentRequirementStatus>))]
public enum SubscriptionConsentRequirementStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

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
