using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>ReportStatusQuery.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportStatusQuery>))]
public enum ReportStatusQuery
{
    /// <summary>Return reports where the status is pending. Returned reports are created, but Paddle is processing them.</summary>
    [JsonStringEnumMemberName("pending")]
    Pending,

    /// <summary>Return reports where the status is ready. Returned reports are fully processed and are ready for download.</summary>
    [JsonStringEnumMemberName("ready")]
    Ready,

    /// <summary>Return reports where the status is failed. Returned reports encountered problems in processing.</summary>
    [JsonStringEnumMemberName("failed")]
    Failed,

    /// <summary>Return reports where the status is expired. Returned reports are no longer accessible.</summary>
    [JsonStringEnumMemberName("expired")]
    Expired,
}
