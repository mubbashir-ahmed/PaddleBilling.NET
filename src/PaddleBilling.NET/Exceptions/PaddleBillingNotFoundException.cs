using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>Thrown for <c>404 Not Found</c> responses.</summary>
public sealed class PaddleBillingNotFoundException : PaddleBillingApiException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingNotFoundException"/> class.</summary>
    public PaddleBillingNotFoundException(string message)
        : this(message, new PaddleBillingErrorInfo())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingNotFoundException"/> class.</summary>
    /// <param name="message">The error message.</param>
    /// <param name="error">What Paddle said about the failure.</param>
    public PaddleBillingNotFoundException(string message, PaddleBillingErrorInfo error)
        : base(HttpStatusCode.NotFound, message, error)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingNotFoundException"/> class.</summary>
    [Obsolete("Use the constructor that takes a PaddleBillingErrorInfo. Will be removed in v0.4.0.")]
    public PaddleBillingNotFoundException(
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
