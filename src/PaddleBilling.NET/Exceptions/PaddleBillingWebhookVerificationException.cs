using PaddleBilling.NET.Models.Webhooks;

namespace PaddleBilling.NET.Exceptions;

/// <summary>
/// Thrown when an inbound webhook payload fails <c>Paddle-Signature</c> verification.
/// </summary>
public sealed class PaddleBillingWebhookVerificationException : PaddleBillingException
{
    private const string DefaultMessage = "The webhook signature could not be verified.";

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingWebhookVerificationException"/> class.</summary>
    public PaddleBillingWebhookVerificationException()
        : base(DefaultMessage)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingWebhookVerificationException"/> class.</summary>
    /// <param name="failure">Why the check failed. Also chooses the message.</param>
    public PaddleBillingWebhookVerificationException(WebhookVerificationFailure failure)
        : base(MessageFor(failure))
    {
        Failure = failure;
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingWebhookVerificationException"/> class.</summary>
    /// <param name="message">The message that describes the error.</param>
    public PaddleBillingWebhookVerificationException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingWebhookVerificationException"/> class.</summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public PaddleBillingWebhookVerificationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>Why the check failed. <see cref="WebhookVerificationFailure.None"/> when no reason was given.</summary>
    public WebhookVerificationFailure Failure { get; }

    private static string MessageFor(WebhookVerificationFailure failure) => failure switch
    {
        WebhookVerificationFailure.MissingHeader => "The webhook has no Paddle-Signature header.",
        WebhookVerificationFailure.MalformedHeader => "The Paddle-Signature header is not in the form ts=<unix>;h1=<hex>.",
        WebhookVerificationFailure.TimestampOutOfRange =>
            "The Paddle-Signature timestamp is outside WebhookTolerance. Check the server clock, or the request was replayed.",
        WebhookVerificationFailure.SignatureMismatch =>
            "The Paddle-Signature does not match the body. Check the webhook secret, and that the body was read unchanged.",
        _ => DefaultMessage,
    };
}
