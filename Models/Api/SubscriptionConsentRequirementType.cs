using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of consent required for successful renewal.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<SubscriptionConsentRequirementType>))]
public enum SubscriptionConsentRequirementType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Consent required because the trial period is ending.</summary>
    [JsonStringEnumMemberName("trial_ending")]
    TrialEnding,

    /// <summary>Consent required because an initial discount is ending.</summary>
    [JsonStringEnumMemberName("introductory_discount_ending")]
    IntroductoryDiscountEnding,
}
