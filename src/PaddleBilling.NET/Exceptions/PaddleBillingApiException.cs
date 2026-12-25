using System.Net;

namespace PaddleBilling.NET.Exceptions;

/// <summary>
/// Thrown when the Paddle Billing API returns a non-success HTTP status code.
/// </summary>
public class PaddleBillingApiException : PaddleBillingException
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingApiException"/> class.</summary>
    public PaddleBillingApiException(HttpStatusCode statusCode, string message)
        : this(statusCode, message, new PaddleBillingErrorInfo())
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingApiException"/> class.</summary>
    /// <param name="statusCode">HTTP status code returned by the API.</param>
    /// <param name="message">The error message.</param>
    /// <param name="error">What Paddle said about the failure.</param>
    /// <param name="innerException">The exception that caused this one, if any.</param>
    public PaddleBillingApiException(
        HttpStatusCode statusCode,
        string message,
        PaddleBillingErrorInfo error,
        Exception? innerException = null)
        : base(message, innerException!)
    {
        StatusCode = statusCode;
        Error = error ?? throw new ArgumentNullException(nameof(error));
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingApiException"/> class.</summary>
    [Obsolete("Use the constructor that takes a PaddleBillingErrorInfo. Will be removed in v0.4.0.")]
    public PaddleBillingApiException(
        HttpStatusCode statusCode,
        string message,
        string? rawResponseBody = null,
        string? requestId = null,
        string? errorType = null,
        string? errorCode = null,
        string? documentationUrl = null,
        Exception? innerException = null)
        : this(statusCode, message, Info(rawResponseBody, requestId, errorType, errorCode, documentationUrl), innerException)
    {
    }

    /// <summary>HTTP status code returned by the API.</summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>What Paddle said about the failure: error type, code, detail, field errors, request id and raw body.</summary>
    public PaddleBillingErrorInfo Error { get; }

    /// <summary>Raw response body, preserved for diagnostics. Same as <see cref="PaddleBillingErrorInfo.RawResponseBody"/>.</summary>
    public string? RawResponseBody => Error.RawResponseBody;

    /// <summary>Paddle <c>meta.request_id</c> or the <c>Request-Id</c> header. Same as <see cref="PaddleBillingErrorInfo.RequestId"/>.</summary>
    public string? RequestId => Error.RequestId;

    /// <summary>Paddle <c>error.type</c>, when present. Same as <see cref="PaddleBillingErrorInfo.Type"/>.</summary>
    public string? ErrorType => Error.Type;

    /// <summary>Paddle <c>error.code</c>, when present. Same as <see cref="PaddleBillingErrorInfo.Code"/>.</summary>
    public string? ErrorCode => Error.Code;

    /// <summary>Paddle <c>error.documentation_url</c>, when present. Same as <see cref="PaddleBillingErrorInfo.DocumentationUrl"/>.</summary>
    public string? DocumentationUrl => Error.DocumentationUrl;

    /// <summary>Builds the error info for the obsolete constructors of this class and its subclasses.</summary>
    internal static PaddleBillingErrorInfo Info(
        string? rawResponseBody,
        string? requestId,
        string? errorType,
        string? errorCode,
        string? documentationUrl,
        IReadOnlyList<PaddleBillingFieldError>? errors = null)
        => new(errorType, errorCode, detail: null, documentationUrl, requestId, errors, rawResponseBody);
}
