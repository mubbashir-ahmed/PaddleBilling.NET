using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>Thrown for <c>400 Bad Request</c> responses, including field validation failures.</summary>
public sealed class PaddleBillingValidationException : PaddleBillingApiException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingValidationException"/> class.</summary>
    public PaddleBillingValidationException(string message)
        : this(message, new PaddleBillingErrorInfo())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingValidationException"/> class.</summary>
    /// <param name="message">The error message.</param>
    /// <param name="error">What Paddle said about the failure, including its field errors.</param>
    public PaddleBillingValidationException(string message, PaddleBillingErrorInfo error)
        : base(HttpStatusCode.BadRequest, message, error)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingValidationException"/> class.</summary>
    [Obsolete("Use the constructor that takes a PaddleBillingErrorInfo. Will be removed in v0.4.0.")]
    public PaddleBillingValidationException(
        string message,
        IReadOnlyList<PaddleBillingFieldError>? errors = null,
        string? rawResponseBody = null,
        string? requestId = null,
        string? errorType = null,
        string? errorCode = null,
        string? documentationUrl = null)
        : this(message, Info(rawResponseBody, requestId, errorType, errorCode, documentationUrl, errors))
    {
    }

    /// <summary>Field errors from <c>error.errors</c>. Empty when Paddle did not return any. Same as <see cref="PaddleBillingErrorInfo.Errors"/>.</summary>
    public IReadOnlyList<PaddleBillingFieldError> Errors => Error.Errors;
}
