using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Describes how this notification was created.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<NotificationOrigin>))]
public enum NotificationOrigin
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Notification created when a subscribed event occurred.</summary>
    [JsonStringEnumMemberName("event")]
    Event,

    /// <summary>Notification created when a notification with the origin event was replayed.</summary>
    [JsonStringEnumMemberName("replay")]
    Replay,
}
