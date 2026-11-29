using System.Text.Json;

namespace PaddleBilling.NET.Models.Webhooks.Events;

/// <summary>
/// A verified, parsed Paddle notification. Known <c>event_type</c> values map to a sealed record;
/// unrecognised names surface as <see cref="UnknownWebhookEvent"/>.
/// </summary>
public abstract record PaddleBillingWebhookEvent
{
    /// <summary>Paddle <c>event_id</c>.</summary>
    public string? EventId { get; init; }

    /// <summary>Paddle <c>event_type</c>, for example <c>transaction.completed</c>.</summary>
    public string? EventType { get; init; }

    /// <summary>When the event occurred.</summary>
    public DateTimeOffset OccurredAt { get; init; }

    /// <summary>Paddle <c>notification_id</c>.</summary>
    public string? NotificationId { get; init; }
}

/// <summary>
/// A webhook event whose <c>data</c> payload is <typeparamref name="TData"/>.
/// </summary>
/// <typeparam name="TData">The entity carried by the event.</typeparam>
public abstract record PaddleBillingWebhookEvent<TData> : PaddleBillingWebhookEvent
{
    /// <summary>The deserialized <c>data</c> object. <c>null</c> when the payload omitted it.</summary>
    public TData? Data { get; init; }
}

/// <summary>
/// An event name this SDK version does not recognise. <see cref="RawData"/> keeps the payload.
/// </summary>
public sealed record UnknownWebhookEvent : PaddleBillingWebhookEvent
{
    /// <summary>The unparsed <c>data</c> element.</summary>
    public JsonElement RawData { get; init; }
}
