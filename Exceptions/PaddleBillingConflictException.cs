using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>Thrown for <c>409 Conflict</c> responses.</summary>
public sealed class PaddleBillingConflictException : PaddleBillingApiException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingConflictException"/> class.</summary>
    public PaddleBillingConflictException(
        string message,
        string? rawResponseBody = null,
        string? requestId = null,
        string? errorType = null,
        string? errorCode = null,
        string? documentationUrl = null)
        : base(HttpStatusCode.Conflict, message, rawResponseBody, requestId, errorType, errorCode, documentationUrl)
    {
    }
}
