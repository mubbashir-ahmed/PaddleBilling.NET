using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this report. Set automatically by Paddle. Reports are created as pending initially, then move to ready when they're available to download.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportStatus>))]
public enum ReportStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Report created, but Paddle is processing it. It's not yet ready for download.</summary>
    [JsonStringEnumMemberName("pending")]
    Pending,

    /// <summary>Report fully processed by Paddle and ready for download.</summary>
    [JsonStringEnumMemberName("ready")]
    Ready,

    /// <summary>There was a problem processing this report.</summary>
    [JsonStringEnumMemberName("failed")]
    Failed,

    /// <summary>Report has expired and is no longer accessible.</summary>
    [JsonStringEnumMemberName("expired")]
    Expired,
}
