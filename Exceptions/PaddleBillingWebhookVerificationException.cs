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
}
