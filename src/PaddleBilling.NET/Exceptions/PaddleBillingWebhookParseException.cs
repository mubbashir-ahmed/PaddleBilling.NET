namespace PaddleBilling.NET.Exceptions;

/// <summary>
/// Thrown when a webhook body cannot be read: it is not valid JSON, has no <c>event_type</c>, or its <c>data</c>
/// does not match the event's type. When the body was verified first, it really came from Paddle, so retrying
/// will not help: keep <see cref="RawBody"/> to process later, and answer 200 to stop Paddle resending it.
/// </summary>
public sealed class PaddleBillingWebhookParseException : PaddleBillingException
{
    private const string DefaultMessage = "The webhook payload could not be read.";

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingWebhookParseException"/> class.</summary>
    public PaddleBillingWebhookParseException()
        : base(DefaultMessage)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingWebhookParseException"/> class.</summary>
    /// <param name="message">The message that describes the error.</param>
    public PaddleBillingWebhookParseException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingWebhookParseException"/> class.</summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public PaddleBillingWebhookParseException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingWebhookParseException"/> class.</summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="eventType">The <c>event_type</c>, if the body had one.</param>
    /// <param name="eventId">The <c>event_id</c>, if the body had one.</param>
    /// <param name="rawBody">The webhook body as received.</param>
    /// <param name="innerException">The exception that is the cause of the current exception, if any.</param>
    public PaddleBillingWebhookParseException(string message, string? eventType, string? eventId, string rawBody, Exception? innerException)
        : base(message, innerException!)
    {
        EventType = eventType;
        EventId = eventId;
        RawBody = rawBody ?? string.Empty;
    }

    /// <summary>The <c>event_type</c>, or <c>null</c> when the body is not valid JSON or has none.</summary>
    public string? EventType { get; }

    /// <summary>The <c>event_id</c>, or <c>null</c> when the body is not valid JSON or has none.</summary>
    public string? EventId { get; }

    /// <summary>The webhook body as received. Empty when the exception was not created by the parser.</summary>
    public string RawBody { get; } = string.Empty;
}
