using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>Thrown for <c>404 Not Found</c> responses.</summary>
public sealed class PaddleBillingNotFoundException : PaddleBillingApiException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingNotFoundException"/> class.</summary>
    public PaddleBillingNotFoundException(
        string message,
        string? rawResponseBody = null,
        string? requestId = null,
        string? errorType = null,
        string? errorCode = null,
        string? documentationUrl = null)
        : base(HttpStatusCode.NotFound, message, rawResponseBody, requestId, errorType, errorCode, documentationUrl)
    {
    }
}
