using System.Text.Json;

namespace PaddleBilling.NET.Models.Webhooks.Events;

/// <summary>
/// A verified, parsed Paddle notification. Known <c>event_type</c> values map to a sealed record;
/// unrecognised names surface as <see cref="UnknownWebhookEvent"/>.
/// </summary>
public abstract record PaddleBillingWebhookEvent
{
    /// <summary>
    /// Paddle <c>event_id</c>. The same for every delivery of one event: retries, replays, and each notification
    /// destination. Deduplicate on this.
    /// </summary>
    public string? EventId { get; init; }

    /// <summary>Paddle <c>event_type</c>, for example <c>transaction.completed</c>.</summary>
    public string? EventType { get; init; }

    /// <summary>When the event occurred.</summary>
    public DateTimeOffset OccurredAt { get; init; }

    /// <summary>
    /// Paddle <c>notification_id</c>. Differs per notification destination, and a replay gets a new one,
    /// so don't deduplicate on it.
    /// </summary>
    public string? NotificationId { get; init; }

    /// <summary>
    /// The unparsed <c>data</c> element. Use it to read a field this SDK version does not model yet.
    /// </summary>
    public JsonElement RawData { get; init; }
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
/// An event name this SDK version does not recognise. <see cref="PaddleBillingWebhookEvent.RawData"/> keeps the payload.
/// </summary>
public sealed record UnknownWebhookEvent : PaddleBillingWebhookEvent;
