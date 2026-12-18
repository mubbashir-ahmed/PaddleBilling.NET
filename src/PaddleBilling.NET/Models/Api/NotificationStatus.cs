using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this notification.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<NotificationStatus>))]
public enum NotificationStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Paddle hasn't yet tried to deliver this notification.</summary>
    [JsonStringEnumMemberName("not_attempted")]
    NotAttempted,

    /// <summary>Paddle tried to deliver this notification, but it failed. It's scheduled to be retried.</summary>
    [JsonStringEnumMemberName("needs_retry")]
    NeedsRetry,

    /// <summary>Paddle delivered this notification successfully.</summary>
    [JsonStringEnumMemberName("delivered")]
    Delivered,

    /// <summary>Paddle tried to deliver this notification, but all attempts failed. It's not scheduled to be retried.</summary>
    [JsonStringEnumMemberName("failed")]
    Failed,
}
