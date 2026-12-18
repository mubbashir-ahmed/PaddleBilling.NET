using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>Thrown for <c>401 Unauthorized</c> responses.</summary>
public sealed class PaddleBillingAuthenticationException : PaddleBillingApiException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingAuthenticationException"/> class.</summary>
    public PaddleBillingAuthenticationException(
        string message,
        string? rawResponseBody = null,
        string? requestId = null,
        string? errorType = null,
        string? errorCode = null,
        string? documentationUrl = null)
        : base(HttpStatusCode.Unauthorized, message, rawResponseBody, requestId, errorType, errorCode, documentationUrl)
    {
    }
}
