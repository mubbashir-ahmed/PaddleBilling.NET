using System.Text;
using System.Text.Json;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Interfaces.Services;
using PaddleBilling.NET.Models.Webhooks.Events;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Services;

/// <inheritdoc cref="IWebhookEventParser"/>
public sealed partial class WebhookEventParser : IWebhookEventParser
{
    private const string NotJson = "The webhook payload was not valid JSON.";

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

        try
        {
            return Read(JsonSerializer.Deserialize<WebhookPayload>(rawBody, PaddleBillingJsonOptions.Default));
        }
        catch (JsonException ex)
        {
            throw new PaddleBillingWebhookParseException(NotJson, null, null, rawBody, ex);
        }
        catch (ReadFailure failure)
        {
            throw failure.WithBody(rawBody);
        }
    }

    /// <inheritdoc />
    public PaddleBillingWebhookEvent Parse(ReadOnlySpan<byte> rawBody)
    {
        try
        {
            return Read(JsonSerializer.Deserialize<WebhookPayload>(rawBody, PaddleBillingJsonOptions.Default));
        }
        catch (JsonException ex)
        {
            throw new PaddleBillingWebhookParseException(NotJson, null, null, Text(rawBody), ex);
        }
        catch (ReadFailure failure)
        {
            throw failure.WithBody(Text(rawBody));
        }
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
    public PaddleBillingWebhookEvent VerifyAndParse(ReadOnlySpan<byte> rawBody, string signatureHeader)
    {
        if (!_verifier.Verify(rawBody, signatureHeader, out var failure))
        {
            throw new PaddleBillingWebhookVerificationException(failure);
        }

        return Parse(rawBody);
    }

    /// <inheritdoc />
    public async Task<PaddleBillingWebhookEvent> VerifyAndParseAsync(Stream rawBody, string signatureHeader, CancellationToken cancellationToken = default)
    {
        if (rawBody is null)
        {
            throw new ArgumentNullException(nameof(rawBody));
        }

        // The signature covers the whole body, so it has to be read in full before anything can be checked.
        using var buffer = new MemoryStream();
        await rawBody.CopyToAsync(buffer, 81920, cancellationToken).ConfigureAwait(false);
        return VerifyAndParse(new ReadOnlySpan<byte>(buffer.GetBuffer(), 0, (int)buffer.Length), signatureHeader);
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

    /// <inheritdoc />
    public bool TryVerifyAndParse(ReadOnlySpan<byte> rawBody, string signatureHeader, out PaddleBillingWebhookEvent? webhookEvent)
    {
        webhookEvent = null;

        if (!_verifier.Verify(rawBody, signatureHeader))
        {
            return false;
        }

        webhookEvent = Parse(rawBody);
        return true;
    }

    private static PaddleBillingWebhookEvent Read(WebhookPayload? payload)
    {
        if (string.IsNullOrWhiteSpace(payload?.EventType))
        {
            throw new ReadFailure("The webhook payload was missing the required 'event_type'.", null, payload?.EventId, null);
        }

        return CreateKnown(payload!);
    }

    private static string Text(ReadOnlySpan<byte> rawBody) => Encoding.UTF8.GetString(rawBody.ToArray());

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
                throw new ReadFailure(
                    $"The '{payload.EventType}' webhook (event '{payload.EventId}') was verified, but its 'data' " +
                    $"could not be read as {typeof(TData).Name}.",
                    payload.EventType,
                    payload.EventId,
                    ex);
            }
        }

        return new TEvent
        {
            EventId = payload.EventId,
            EventType = payload.EventType,
            OccurredAt = payload.OccurredAt,
            NotificationId = payload.NotificationId,
            RawData = payload.Data,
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

    // Thrown while reading the payload, where the raw body isn't at hand; the public method adds it.
    private sealed class ReadFailure : Exception
    {
        private readonly string? _eventType;
        private readonly string? _eventId;

        public ReadFailure(string message, string? eventType, string? eventId, Exception? innerException)
            : base(message, innerException)
        {
            _eventType = eventType;
            _eventId = eventId;
        }

        public PaddleBillingWebhookParseException WithBody(string rawBody)
            => new(Message, _eventType, _eventId, rawBody, InnerException);
    }

    private sealed class WebhookPayload
    {
        public string? EventId { get; set; }

        public string? EventType { get; set; }

        public DateTimeOffset OccurredAt { get; set; }

        public string? NotificationId { get; set; }

        public JsonElement Data { get; set; }
    }
}
