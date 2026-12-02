using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this adjustment. Set automatically by Paddle. Most refunds for live accounts are created with the status of pending_approval until reviewed by Paddle, but some are automatically approved. For sandbox accounts, Paddle automatically approves refunds every ten minutes. Credit adjustments don't require approval from Paddle, so they're created as approved.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<AdjustmentStatus>))]
public enum AdjustmentStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Adjustment is pending approval by Paddle. Most refunds for live accounts must be approved by Paddle.</summary>
    [JsonStringEnumMemberName("pending_approval")]
    PendingApproval,

    /// <summary>Adjustment is approved. Default for credits. Set when Paddle approves a refund that was pending_approval.</summary>
    [JsonStringEnumMemberName("approved")]
    Approved,

    /// <summary>Adjustment has been rejected. Set when Paddle rejects a refund that was pending_approval.</summary>
    [JsonStringEnumMemberName("rejected")]
    Rejected,

    /// <summary>Adjustment has been reversed. Set by Paddle when a chargeback_reversal or credit_reversal adjustment is created for this adjustment.</summary>
    [JsonStringEnumMemberName("reversed")]
    Reversed,
}
