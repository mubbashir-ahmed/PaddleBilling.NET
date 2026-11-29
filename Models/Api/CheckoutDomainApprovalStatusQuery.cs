using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status filter for listing checkout domains.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CheckoutDomainApprovalStatusQuery>))]
public enum CheckoutDomainApprovalStatusQuery
{
    /// <summary>Return the checkout domains that are newly added and pending review.</summary>
    [JsonStringEnumMemberName("pending_review")]
    PendingReview,

    /// <summary>Return the checkout domains that have been approved and can be used for checkouts.</summary>
    [JsonStringEnumMemberName("approved")]
    Approved,

    /// <summary>Return the checkout domains that have been rejected and cannot be used for checkouts.</summary>
    [JsonStringEnumMemberName("rejected")]
    Rejected,

    /// <summary>Return the checkout domains that are currently under review by Paddle.</summary>
    [JsonStringEnumMemberName("in_review")]
    InReview,

    /// <summary>Return the checkout domains that were soft-declined and can be resubmitted by the seller.</summary>
    [JsonStringEnumMemberName("action_required")]
    ActionRequired,
}
