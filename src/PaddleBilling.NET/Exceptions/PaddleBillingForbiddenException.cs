using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>Thrown for <c>403 Forbidden</c> responses.</summary>
public sealed class PaddleBillingForbiddenException : PaddleBillingApiException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingForbiddenException"/> class.</summary>
    public PaddleBillingForbiddenException(string message)
        : this(message, new PaddleBillingErrorInfo())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingForbiddenException"/> class.</summary>
    /// <param name="message">The error message.</param>
    /// <param name="error">What Paddle said about the failure.</param>
    public PaddleBillingForbiddenException(string message, PaddleBillingErrorInfo error)
        : base(HttpStatusCode.Forbidden, message, error)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingForbiddenException"/> class.</summary>
    [Obsolete("Use the constructor that takes a PaddleBillingErrorInfo. Will be removed in v0.4.0.")]
    public PaddleBillingForbiddenException(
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
