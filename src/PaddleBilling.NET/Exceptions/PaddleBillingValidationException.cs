using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>Thrown for <c>400 Bad Request</c> responses, including field validation failures.</summary>
public sealed class PaddleBillingValidationException : PaddleBillingApiException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingValidationException"/> class.</summary>
    public PaddleBillingValidationException(
        string message,
        IReadOnlyList<PaddleBillingFieldError>? errors = null,
        string? rawResponseBody = null,
        string? requestId = null,
        string? errorType = null,
        string? errorCode = null,
        string? documentationUrl = null)
        : base(HttpStatusCode.BadRequest, message, rawResponseBody, requestId, errorType, errorCode, documentationUrl)
    {
        Errors = errors ?? Array.Empty<PaddleBillingFieldError>();
    }

    /// <summary>Field errors from <c>error.errors</c>. Empty when Paddle did not return any.</summary>
    public IReadOnlyList<PaddleBillingFieldError> Errors { get; }
}
