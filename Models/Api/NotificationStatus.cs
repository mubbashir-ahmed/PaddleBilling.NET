using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of this notification.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<NotificationStatus>))]
public enum NotificationStatus
{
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
