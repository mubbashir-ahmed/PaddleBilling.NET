using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Return entities that match the specified status. Use a comma-separated list to specify multiple status values.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<AdjustmentStatusQuery>))]
public enum AdjustmentStatusQuery
{
    /// <summary>Return adjustments where the status is pending_approval. Returned adjustments are refunds that are pending approval by Paddle.</summary>
    [JsonStringEnumMemberName("pending_approval")]
    PendingApproval,

    /// <summary>Return adjustments where the status is approved. Returned adjustments are credits or refunds that have been approved by Paddle.</summary>
    [JsonStringEnumMemberName("approved")]
    Approved,

    /// <summary>Return adjustments where the status is rejected. Returned adjustments are rejected refunds.</summary>
    [JsonStringEnumMemberName("rejected")]
    Rejected,

    /// <summary>Return adjustments where the status is reversed.</summary>
    [JsonStringEnumMemberName("reversed")]
    Reversed,
}
