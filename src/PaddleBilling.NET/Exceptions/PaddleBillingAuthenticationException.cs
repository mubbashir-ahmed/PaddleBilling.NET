using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>Thrown for <c>401 Unauthorized</c> responses.</summary>
public sealed class PaddleBillingAuthenticationException : PaddleBillingApiException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingAuthenticationException"/> class.</summary>
    public PaddleBillingAuthenticationException(string message)
        : this(message, new PaddleBillingErrorInfo())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingAuthenticationException"/> class.</summary>
    /// <param name="message">The error message.</param>
    /// <param name="error">What Paddle said about the failure.</param>
    public PaddleBillingAuthenticationException(string message, PaddleBillingErrorInfo error)
        : base(HttpStatusCode.Unauthorized, message, error)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingAuthenticationException"/> class.</summary>
    [Obsolete("Use the constructor that takes a PaddleBillingErrorInfo. Will be removed in v0.4.0.")]
    public PaddleBillingAuthenticationException(
        string message,
        string? rawResponseBody = null,
        string? requestId = null,
        string? errorType = null,
        string? errorCode = null,
        string? documentationUrl = null)
        : this(message, Info(rawResponseBody, requestId, errorType, errorCode, documentationUrl))
    {
    }
}
