namespace PaddleBilling.NET.Models;

/// <summary>Represents a notification replay entity.</summary>
public sealed class NotificationReplay
{
    /// <summary>Unique Paddle ID for this notification, prefixed with ntf_.</summary>
    public string? NotificationId { get; set; }
}
