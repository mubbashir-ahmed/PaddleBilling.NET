namespace PaddleBilling.NET.Models;

/// <summary>Represents a notification destination when creating notification destinations.</summary>
public sealed class NotificationSettingCreate
{
    /// <summary>Unique Paddle ID for this notification setting, prefixed with ntfset_.</summary>
    public string? Id { get; set; }

    /// <summary>Short description for this notification destination. Shown in the Paddle Dashboard.</summary>
    public string? Description { get; set; }

    /// <summary>Where notifications should be sent for this destination.</summary>
    public NotificationSettingType? Type { get; set; }

    /// <summary>Webhook endpoint URL or email address.</summary>
    public string? Destination { get; set; }

    /// <summary>Whether Paddle should try to deliver events to this notification destination.</summary>
    public bool? Active { get; set; }

    /// <summary>API version that returned objects for events should conform to. Must be a valid version of the Paddle API. Can't be a version older than your account default. If omitted, defaults to your account default version.</summary>
    public int? ApiVersion { get; set; }

    /// <summary>Whether potentially sensitive fields should be sent to this notification destination. If omitted, defaults to false.</summary>
    public bool? IncludeSensitiveFields { get; set; }

    /// <summary>Subscribed events for this notification destination. When creating or updating a notification destination, pass an array of event type names only. Paddle returns the complete event type object.</summary>
    public IReadOnlyList<NotificationSettingCreateSubscribedEventsItem>? SubscribedEvents { get; set; }

    /// <summary>Webhook destination secret key, prefixed with pdl_ntfset_. Used for signature verification.</summary>
    public string? EndpointSecretKey { get; set; }

    /// <summary>Whether Paddle should deliver real platform events, simulation events or both to this notification destination. If omitted, defaults to platform.</summary>
    public NotificationSettingTrafficSource? TrafficSource { get; set; }
}
