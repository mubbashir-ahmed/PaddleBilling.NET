using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Key of the verification step.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<VerificationStepKey>))]
public enum VerificationStepKey
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>The account holder submits the prerequisite account details.</summary>
    [JsonStringEnumMemberName("account_setup")]
    AccountSetup,

    /// <summary>Paddle reviews the domain.</summary>
    [JsonStringEnumMemberName("domain_review")]
    DomainReview,

    /// <summary>Paddle validates the business. Public companies and sole traders don't need this step.</summary>
    [JsonStringEnumMemberName("business_identification")]
    BusinessIdentification,

    /// <summary>Paddle validates the stakeholders of the business. Public companies don't need this step.</summary>
    [JsonStringEnumMemberName("identity_verification")]
    IdentityVerification,

    /// <summary>Paddle performs a manual review of the business.</summary>
    [JsonStringEnumMemberName("final_review")]
    FinalReview,

    /// <summary>Paddle submits the business to a third-party provider for automated review. Where an account has no completed domain verification yet, this step stays pending until one completes.</summary>
    [JsonStringEnumMemberName("automated_review")]
    AutomatedReview,
}
