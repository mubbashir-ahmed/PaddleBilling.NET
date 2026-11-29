using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Approval status of this checkout domain. Checkout domains are created as pending_review. It can be pending_review, approved, rejected, in_review, or action_required.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CheckoutDomainApprovalStatus>))]
public enum CheckoutDomainApprovalStatus
{
    /// <summary>Domain is newly added and is pending review.</summary>
    [JsonStringEnumMemberName("pending_review")]
    PendingReview,

    /// <summary>Domain has been approved and can be used for checkouts.</summary>
    [JsonStringEnumMemberName("approved")]
    Approved,

    /// <summary>Domain has been rejected and cannot be used for checkouts.</summary>
    [JsonStringEnumMemberName("rejected")]
    Rejected,

    /// <summary>Domain is currently under review by Paddle.</summary>
    [JsonStringEnumMemberName("in_review")]
    InReview,

    /// <summary>Domain was soft-declined during review. The seller can resolve the issue and resubmit the domain.</summary>
    [JsonStringEnumMemberName("action_required")]
    ActionRequired,
}
