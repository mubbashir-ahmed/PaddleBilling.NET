namespace PaddleBilling.NET.Exceptions;

/// <summary>
/// Thrown when Paddle did not respond within the timeout: <c>PaddleBillingOptions.Timeout</c>, or the resilience
/// pipeline's attempt or total timeout. Cancelling your own <see cref="CancellationToken"/> still throws
/// <see cref="OperationCanceledException"/>, not this.
/// </summary>
/// <remarks>
/// For a write such as a create, Paddle may have acted on the request before the timeout. Check whether it happened
/// before sending it again.
/// </remarks>
public sealed class PaddleBillingTimeoutException : PaddleBillingTransportException
{
    private const string DefaultMessage = "Paddle did not respond within the timeout.";

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingTimeoutException"/> class.</summary>
    public PaddleBillingTimeoutException()
        : base(DefaultMessage)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingTimeoutException"/> class.</summary>
    /// <param name="message">The message that describes the error.</param>
    public PaddleBillingTimeoutException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingTimeoutException"/> class.</summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public PaddleBillingTimeoutException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingTimeoutException"/> class.</summary>
    /// <param name="method">The request's HTTP method.</param>
    /// <param name="requestPath">The request path, without the query string.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public PaddleBillingTimeoutException(HttpMethod method, string requestPath, Exception innerException)
        : base(
            method,
            requestPath,
            innerException,
            $"{method} {requestPath} timed out before Paddle responded. Paddle may still have acted on a write: check before sending it again.")
    {
    }
}
