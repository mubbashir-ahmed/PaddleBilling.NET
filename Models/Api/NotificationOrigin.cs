using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Describes how this notification was created.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<NotificationOrigin>))]
public enum NotificationOrigin
{
    /// <summary>Notification created when a subscribed event occurred.</summary>
    [JsonStringEnumMemberName("event")]
    Event,

    /// <summary>Notification created when a notification with the origin event was replayed.</summary>
    [JsonStringEnumMemberName("replay")]
    Replay,
}
