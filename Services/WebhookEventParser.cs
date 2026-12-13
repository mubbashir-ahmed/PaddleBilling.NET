using System.Text.Json;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Interfaces.Services;
using PaddleBilling.NET.Models.Webhooks.Events;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Services;

/// <inheritdoc cref="IWebhookEventParser"/>
public sealed partial class WebhookEventParser : IWebhookEventParser
{
    private readonly IWebhookVerifier _verifier;

    /// <summary>Initializes a new instance of the <see cref="WebhookEventParser"/> class.</summary>
    public WebhookEventParser(IWebhookVerifier verifier)
    {
        _verifier = verifier ?? throw new ArgumentNullException(nameof(verifier));
    }

    /// <inheritdoc />
    public PaddleBillingWebhookEvent Parse(string rawBody)
    {
        if (rawBody is null)
        {
            throw new ArgumentNullException(nameof(rawBody));
        }

        WebhookPayload? payload;
        try
        {
            payload = JsonSerializer.Deserialize<WebhookPayload>(rawBody, PaddleBillingJsonOptions.Default);
        }
        catch (JsonException ex)
        {
            throw new PaddleBillingException("The webhook payload was not valid JSON.", ex);
        }

        if (string.IsNullOrWhiteSpace(payload?.EventType))
        {
            throw new PaddleBillingException("The webhook payload was missing the required 'event_type'.");
        }

        return CreateKnown(payload!);
    }

    /// <inheritdoc />
    public PaddleBillingWebhookEvent VerifyAndParse(string rawBody, string signatureHeader)
    {
        if (rawBody is null)
        {
            throw new ArgumentNullException(nameof(rawBody));
        }

        if (!_verifier.Verify(rawBody, signatureHeader, out var failure))
        {
            throw new PaddleBillingWebhookVerificationException(failure);
        }

        return Parse(rawBody);
    }

    /// <inheritdoc />
    public bool TryVerifyAndParse(string rawBody, string signatureHeader, out PaddleBillingWebhookEvent? webhookEvent)
    {
        webhookEvent = null;

        if (rawBody is null || !_verifier.Verify(rawBody, signatureHeader))
        {
            return false;
        }

        webhookEvent = Parse(rawBody);
        return true;
    }

    private static TEvent Create<TEvent, TData>(WebhookPayload payload)
        where TEvent : PaddleBillingWebhookEvent<TData>, new()
    {
        TData? data = default;
        if (payload.Data.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Null))
        {
            try
            {
                data = payload.Data.Deserialize<TData>(PaddleBillingJsonOptions.Default);
            }
            catch (JsonException ex)
            {
                throw new PaddleBillingException(
                    $"The '{payload.EventType}' webhook (event '{payload.EventId}') was verified, but its 'data' " +
                    $"could not be read as {typeof(TData).Name}.",
                    ex);
            }
        }

        return new TEvent
        {
            EventId = payload.EventId,
            EventType = payload.EventType,
            OccurredAt = payload.OccurredAt,
            NotificationId = payload.NotificationId,
            Data = data,
        };
    }

    private static UnknownWebhookEvent Unknown(WebhookPayload payload)
        => new()
        {
            EventId = payload.EventId,
            EventType = payload.EventType,
            OccurredAt = payload.OccurredAt,
            NotificationId = payload.NotificationId,
            RawData = payload.Data,
        };

    private sealed class WebhookPayload
    {
        public string? EventId { get; set; }

        public string? EventType { get; set; }

        public DateTimeOffset OccurredAt { get; set; }

        public string? NotificationId { get; set; }

        public JsonElement Data { get; set; }
    }
}
