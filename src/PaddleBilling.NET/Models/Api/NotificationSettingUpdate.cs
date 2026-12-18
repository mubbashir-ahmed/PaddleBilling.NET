using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a notification destination when updating notification destinations.</summary>
public sealed class NotificationSettingUpdate
{
    /// <summary>Short description for this notification destination. Shown in the Paddle Dashboard.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Description { get; set; }

    /// <summary>Webhook endpoint URL or email address.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Destination { get; set; }

    /// <summary>Whether Paddle should try to deliver events to this notification destination.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<bool>? Active { get; set; }

    /// <summary>API version that returned objects for events should conform to. Must be a valid version of the Paddle API. Can't be a version older than your account default. Defaults to your account default if omitted.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<int>? ApiVersion { get; set; }

    /// <summary>Whether potentially sensitive fields should be sent to this notification destination.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<bool>? IncludeSensitiveFields { get; set; }

    /// <summary>Subscribed events for this notification destination. When creating or updating a notification destination, pass an array of event type names only. Paddle returns the complete event type object.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<IReadOnlyList<NotificationSettingUpdateSubscribedEventsItem>>? SubscribedEvents { get; set; }

    /// <summary>Whether Paddle should deliver real platform events, simulation events or both to this notification destination.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<NotificationSettingTrafficSource>? TrafficSource { get; set; }
}
