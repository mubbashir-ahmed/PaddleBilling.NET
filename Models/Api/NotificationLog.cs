namespace PaddleBilling.NET.Models;

/// <summary>Represents a notification log entity.</summary>
public sealed class NotificationLog
{
    /// <summary>Unique Paddle ID for this notification log, prefixed with ntflog_.</summary>
    public string? Id { get; set; }

    /// <summary>HTTP code sent by the responding server.</summary>
    public int? ResponseCode { get; set; }

    /// <summary>Content-Type sent by the responding server.</summary>
    public string? ResponseContentType { get; set; }

    /// <summary>Response body sent by the responding server. Typically empty for success responses.</summary>
    public string? ResponseBody { get; set; }

    /// <summary>RFC 3339 datetime string of when Paddle attempted to deliver the related notification.</summary>
    public DateTimeOffset? AttemptedAt { get; set; }
}
