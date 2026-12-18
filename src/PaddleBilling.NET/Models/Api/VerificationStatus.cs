using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Overall status of the verification, derived from the status of its steps.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<VerificationStatus>))]
public enum VerificationStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Verification hasn't started, or is waiting for its next step to start.</summary>
    [JsonStringEnumMemberName("pending")]
    Pending,

    /// <summary>Paddle is running automated checks. No input is required.</summary>
    [JsonStringEnumMemberName("in_progress")]
    InProgress,

    /// <summary>Paddle is reviewing the information provided by the account holder.</summary>
    [JsonStringEnumMemberName("in_review")]
    InReview,

    /// <summary>Action is required before the verification can continue.</summary>
    [JsonStringEnumMemberName("action_required")]
    ActionRequired,

    /// <summary>Verification is complete. For an onboarding verification, the account is ready for live payments.</summary>
    [JsonStringEnumMemberName("completed")]
    Completed,

    /// <summary>Verification didn't complete.</summary>
    [JsonStringEnumMemberName("failed")]
    Failed,

    /// <summary>Verification was canceled and will not continue. No further action is required.</summary>
    [JsonStringEnumMemberName("canceled")]
    Canceled,
}
