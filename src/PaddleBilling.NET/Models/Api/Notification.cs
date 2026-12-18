namespace PaddleBilling.NET.Models;

/// <summary>Represents a notification entity.</summary>
public sealed class Notification
{
    /// <summary>Unique Paddle ID for this notification, prefixed with ntf_.</summary>
    public string? Id { get; set; }

    /// <summary>Type of event sent by Paddle, in the format entity.event_type.</summary>
    public EventTypeName? Type { get; set; }

    /// <summary>Status of this notification.</summary>
    public NotificationStatus? Status { get; set; }

    /// <summary>Notification payload. Includes the new or changed event.</summary>
    public NotificationPayload? Payload { get; set; }

    /// <summary>RFC 3339 datetime string of when this notification occurred.</summary>
    public DateTimeOffset? OccurredAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? DeliveredAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? ReplayedAt { get; set; }

    /// <summary>Describes how this notification was created.</summary>
    public NotificationOrigin? Origin { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? LastAttemptAt { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? RetryAt { get; set; }

    /// <summary>How many times delivery of this notification has been attempted. Automatically incremented by Paddle after an attempt.</summary>
    public int? TimesAttempted { get; set; }

    /// <summary>Unique Paddle ID for this notification setting, prefixed with ntfset_.</summary>
    public string? NotificationSettingId { get; set; }
}
