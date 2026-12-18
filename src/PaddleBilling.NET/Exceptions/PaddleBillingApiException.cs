using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>
/// Thrown when the Paddle Billing API returns a non-success HTTP status code.
/// </summary>
public class PaddleBillingApiException : PaddleBillingException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingApiException"/> class.</summary>
    public PaddleBillingApiException(
        HttpStatusCode statusCode,
        string message,
        string? rawResponseBody = null,
        string? requestId = null,
        string? errorType = null,
        string? errorCode = null,
        string? documentationUrl = null,
        Exception? innerException = null)
        : base(message, innerException!)
    {
        StatusCode = statusCode;
        RawResponseBody = rawResponseBody;
        RequestId = requestId;
        ErrorType = errorType;
        ErrorCode = errorCode;
        DocumentationUrl = documentationUrl;
    }

    /// <summary>HTTP status code returned by the API.</summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>Raw response body, preserved for diagnostics.</summary>
    public string? RawResponseBody { get; }

    /// <summary>Paddle <c>meta.request_id</c> or the <c>Request-Id</c> header.</summary>
    public string? RequestId { get; }

    /// <summary>Paddle <c>error.type</c>, when present.</summary>
    public string? ErrorType { get; }

    /// <summary>Paddle <c>error.code</c>, when present.</summary>
    public string? ErrorCode { get; }

    /// <summary>Paddle <c>error.documentation_url</c>, when present.</summary>
    public string? DocumentationUrl { get; }
}
