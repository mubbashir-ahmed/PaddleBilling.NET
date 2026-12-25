using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>
/// Thrown for <c>429 Too Many Requests</c> responses. Exposes the server-suggested retry delay
/// (if any) via <see cref="RetryAfter"/>.
/// </summary>
public sealed class PaddleBillingRateLimitException : PaddleBillingApiException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingRateLimitException"/> class.</summary>
    public PaddleBillingRateLimitException(string message)
        : this(message, retryAfter: null, new PaddleBillingErrorInfo())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingRateLimitException"/> class.</summary>
    /// <param name="message">The error message.</param>
    /// <param name="retryAfter">Server-suggested delay from the <c>Retry-After</c> header.</param>
    /// <param name="error">What Paddle said about the failure.</param>
    public PaddleBillingRateLimitException(string message, TimeSpan? retryAfter, PaddleBillingErrorInfo error)
        : base((HttpStatusCode)429, message, error)
    {
        RetryAfter = retryAfter;
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingRateLimitException"/> class.</summary>
    [Obsolete("Use the constructor that takes a PaddleBillingErrorInfo. Will be removed in v0.4.0.")]
    public PaddleBillingRateLimitException(
        string message,
        TimeSpan? retryAfter = null,
        string? rawResponseBody = null,
        string? requestId = null,
        string? errorType = null,
        string? errorCode = null,
        string? documentationUrl = null)
        : this(message, retryAfter, Info(rawResponseBody, requestId, errorType, errorCode, documentationUrl))
    {
    }

    /// <summary>Server-suggested delay parsed from the <c>Retry-After</c> header.</summary>
    public TimeSpan? RetryAfter { get; }
}
