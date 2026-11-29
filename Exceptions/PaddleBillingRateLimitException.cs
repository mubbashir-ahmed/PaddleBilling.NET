using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>
/// Thrown for <c>429 Too Many Requests</c> responses. Exposes the server-suggested retry delay
/// (if any) via <see cref="RetryAfter"/>.
/// </summary>
public sealed class PaddleBillingRateLimitException : PaddleBillingApiException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingRateLimitException"/> class.</summary>
    public PaddleBillingRateLimitException(
        string message,
        TimeSpan? retryAfter = null,
        string? rawResponseBody = null,
        string? requestId = null,
        string? errorType = null,
        string? errorCode = null,
        string? documentationUrl = null)
        : base((HttpStatusCode)429, message, rawResponseBody, requestId, errorType, errorCode, documentationUrl)
    {
        RetryAfter = retryAfter;
    }

    /// <summary>Server-suggested delay parsed from the <c>Retry-After</c> header.</summary>
    public TimeSpan? RetryAfter { get; }
}
