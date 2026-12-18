namespace PaddleBilling.NET.Models;

/// <summary>Represents an event type.</summary>
public sealed class NotificationSettingSubscribedEventsItem
{
    /// <summary>Type of event sent by Paddle, in the format entity.event_type.</summary>
    public EventTypeName? Name { get; set; }

    /// <summary>Short description of this event type.</summary>
    public string? Description { get; set; }

    /// <summary>Group for this event type. Typically the entity that this event relates to.</summary>
    public string? Group { get; set; }

    /// <summary>List of API versions that this event type supports.</summary>
    public IReadOnlyList<int>? AvailableVersions { get; set; }
}
