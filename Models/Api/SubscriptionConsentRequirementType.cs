using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of consent required for successful renewal.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<SubscriptionConsentRequirementType>))]
public enum SubscriptionConsentRequirementType
{
    /// <summary>Consent required because the trial period is ending.</summary>
    [JsonStringEnumMemberName("trial_ending")]
    TrialEnding,

    /// <summary>Consent required because an initial discount is ending.</summary>
    [JsonStringEnumMemberName("introductory_discount_ending")]
    IntroductoryDiscountEnding,
}
