using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>Thrown for <c>403 Forbidden</c> responses.</summary>
public sealed class PaddleBillingForbiddenException : PaddleBillingApiException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingForbiddenException"/> class.</summary>
    public PaddleBillingForbiddenException(
        string message,
        string? rawResponseBody = null,
        string? requestId = null,
        string? errorType = null,
        string? errorCode = null,
        string? documentationUrl = null)
        : base(HttpStatusCode.Forbidden, message, rawResponseBody, requestId, errorType, errorCode, documentationUrl)
    {
    }
}
