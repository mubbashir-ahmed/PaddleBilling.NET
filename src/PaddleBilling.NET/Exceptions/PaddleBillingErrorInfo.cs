namespace PaddleBilling.NET.Exceptions;

/// <summary>
/// What Paddle said about a failed request: the <c>error</c> object of the response body, its request id, and the raw
/// body. Available on every <see cref="PaddleBillingApiException"/> as <see cref="PaddleBillingApiException.Error"/>.
/// </summary>
public sealed class PaddleBillingErrorInfo
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingErrorInfo"/> class.</summary>
    /// <param name="type">Paddle <c>error.type</c>.</param>
    /// <param name="code">Paddle <c>error.code</c>.</param>
    /// <param name="detail">Paddle <c>error.detail</c>.</param>
    /// <param name="documentationUrl">Paddle <c>error.documentation_url</c>.</param>
    /// <param name="requestId">The <c>Request-Id</c> header, or <c>meta.request_id</c>.</param>
    /// <param name="errors">Field errors from <c>error.errors</c>.</param>
    /// <param name="rawResponseBody">The response body as received.</param>
    public PaddleBillingErrorInfo(
        string? type = null,
        string? code = null,
        string? detail = null,
        string? documentationUrl = null,
        string? requestId = null,
        IReadOnlyList<PaddleBillingFieldError>? errors = null,
        string? rawResponseBody = null)
    {
        Type = type;
        Code = code;
        Detail = detail;
        DocumentationUrl = documentationUrl;
        RequestId = requestId;
        Errors = errors ?? Array.Empty<PaddleBillingFieldError>();
        RawResponseBody = rawResponseBody;
    }

    /// <summary>Paddle <c>error.type</c>, for example <c>request_error</c>, when present.</summary>
    public string? Type { get; }

    /// <summary>Paddle <c>error.code</c>, for example <c>not_found</c>, when present.</summary>
    public string? Code { get; }

    /// <summary>Paddle <c>error.detail</c>, a human-readable explanation, when present.</summary>
    public string? Detail { get; }

    /// <summary>Paddle <c>error.documentation_url</c>, when present.</summary>
    public string? DocumentationUrl { get; }

    /// <summary>The <c>Request-Id</c> header, or <c>meta.request_id</c> from the body. Quote it to Paddle support.</summary>
    public string? RequestId { get; }

    /// <summary>Field errors from <c>error.errors</c>. Empty when Paddle did not return any.</summary>
    public IReadOnlyList<PaddleBillingFieldError> Errors { get; }

    /// <summary>The response body as received, preserved for diagnostics.</summary>
    public string? RawResponseBody { get; }
}
