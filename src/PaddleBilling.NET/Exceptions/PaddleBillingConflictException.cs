using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>Thrown for <c>409 Conflict</c> responses.</summary>
public sealed class PaddleBillingConflictException : PaddleBillingApiException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingConflictException"/> class.</summary>
    public PaddleBillingConflictException(string message)
        : this(message, new PaddleBillingErrorInfo())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingConflictException"/> class.</summary>
    /// <param name="message">The error message.</param>
    /// <param name="error">What Paddle said about the failure.</param>
    public PaddleBillingConflictException(string message, PaddleBillingErrorInfo error)
        : base(HttpStatusCode.Conflict, message, error)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingConflictException"/> class.</summary>
    [Obsolete("Use the constructor that takes a PaddleBillingErrorInfo. Will be removed in v0.4.0.")]
    public PaddleBillingConflictException(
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
