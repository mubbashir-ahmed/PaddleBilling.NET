namespace PaddleBilling.NET.Exceptions;

/// <summary>
/// Thrown when a request got no response from Paddle: the connection failed, TLS failed, the connection dropped
/// while the response was read, or the resilience pipeline refused to send it (an open circuit breaker or a full
/// concurrency limiter). <see cref="PaddleBillingTimeoutException"/> derives from this for timeouts.
/// </summary>
/// <remarks>
/// For a write such as a create, Paddle may have acted on the request before the connection failed, and the SDK
/// sends no idempotency key. Check whether it happened, for example by listing with the <c>custom_data</c> you sent,
/// before sending it again.
/// </remarks>
public class PaddleBillingTransportException : PaddleBillingException
{
    private const string DefaultMessage = "The request to Paddle got no response.";

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingTransportException"/> class.</summary>
    public PaddleBillingTransportException()
        : base(DefaultMessage)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingTransportException"/> class.</summary>
    /// <param name="message">The message that describes the error.</param>
    public PaddleBillingTransportException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingTransportException"/> class.</summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public PaddleBillingTransportException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingTransportException"/> class.</summary>
    /// <param name="method">The request's HTTP method.</param>
    /// <param name="requestPath">The request path, without the query string.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    /// <param name="message">The message that describes the error. Defaults to one built from the method, path and inner exception.</param>
    public PaddleBillingTransportException(HttpMethod method, string requestPath, Exception innerException, string? message = null)
        : base(message ?? $"{method} {requestPath} got no response from Paddle: {innerException?.Message}", innerException!)
    {
        Method = method;
        RequestPath = requestPath;
    }

    /// <summary>The request's HTTP method, or <c>null</c> when the exception was not created by the SDK.</summary>
    public HttpMethod? Method { get; }

    /// <summary>
    /// The request path, without the query string (a query can hold an email address or other search terms).
    /// <c>null</c> when the exception was not created by the SDK.
    /// </summary>
    public string? RequestPath { get; }
}
