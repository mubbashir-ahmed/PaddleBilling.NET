using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Notification payload. Includes the new or changed event.</summary>
public sealed class NotificationPayload
{
    /// <summary>Unique Paddle ID for this event, prefixed with evt_.</summary>
    public string? EventId { get; set; }

    /// <summary>Type of event sent by Paddle, in the format entity.event_type.</summary>
    public EventTypeName? EventType { get; set; }

    /// <summary>RFC 3339 datetime string of when this event occurred.</summary>
    public DateTimeOffset? OccurredAt { get; set; }

    /// <summary>New or changed entity.</summary>
    public JsonElement? Data { get; set; }

    /// <summary>Unique Paddle ID for this notification, prefixed with ntf_.</summary>
    public string? NotificationId { get; set; }
}
