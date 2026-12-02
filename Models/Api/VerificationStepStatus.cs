using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of the verification step. Steps are created as pending initially, then move through in_progress and in_review states as Paddle processes each step.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<VerificationStepStatus>))]
public enum VerificationStepStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>This step hasn't started yet.</summary>
    [JsonStringEnumMemberName("pending")]
    Pending,

    /// <summary>Paddle is running automated checks for this step. No input is required.</summary>
    [JsonStringEnumMemberName("in_progress")]
    InProgress,

    /// <summary>Paddle is reviewing this step.</summary>
    [JsonStringEnumMemberName("in_review")]
    InReview,

    /// <summary>Action is required before this step can continue.</summary>
    [JsonStringEnumMemberName("action_required")]
    ActionRequired,

    /// <summary>This step didn't complete.</summary>
    [JsonStringEnumMemberName("failed")]
    Failed,

    /// <summary>This step is complete and no further action is required.</summary>
    [JsonStringEnumMemberName("completed")]
    Completed,

    /// <summary>This step was canceled and will not continue. No further action is required.</summary>
    [JsonStringEnumMemberName("canceled")]
    Canceled,
}
