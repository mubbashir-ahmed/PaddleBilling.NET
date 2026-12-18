using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using PaddleBilling.NET.Diagnostics;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Clients.Base;

/// <summary>
/// Shared HTTP plumbing for every resource client: query strings, JSON envelopes,
/// and typed errors. Resource clients call these helpers instead of
/// <see cref="HttpClient"/> directly.
/// </summary>
public abstract class ApiClientBase
{
    private const string RequestIdHeader = "Request-Id";

    /// <summary>Initializes a new instance of the <see cref="ApiClientBase"/> class.</summary>
    protected ApiClientBase(HttpClient httpClient)
    {
        HttpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    /// <summary>The configured client. Base address, timeout, and handlers are attached by DI.</summary>
    protected HttpClient HttpClient { get; }

    /// <summary>Sends <c>GET</c> and reads a single-resource envelope.</summary>
    protected Task<PaddleBillingResponse<T>> GetAsync<T>(
        string requestUri,
        PaddleBillingQuery? query,
        CancellationToken cancellationToken)
        => SendAsync<T>(HttpMethod.Get, requestUri, query, body: null, cancellationToken);

    /// <summary>Sends <c>GET</c> and reads a paginated list envelope.</summary>
    protected Task<PaddleBillingListResponse<T>> GetListAsync<T>(
        string requestUri,
        PaddleBillingQuery? query,
        CancellationToken cancellationToken)
        => SendListAsync<T>(requestUri, query, cancellationToken);

    /// <summary>Sends <c>POST</c> with a JSON body and reads a single-resource envelope.</summary>
    protected Task<PaddleBillingResponse<T>> PostAsync<T>(
        string requestUri,
        object? body,
        PaddleBillingQuery? query,
        CancellationToken cancellationToken)
        => SendAsync<T>(HttpMethod.Post, requestUri, query, body, cancellationToken);

    /// <summary>Sends <c>PATCH</c> with a JSON body and reads a single-resource envelope.</summary>
    protected Task<PaddleBillingResponse<T>> PatchAsync<T>(
        string requestUri,
        object? body,
        PaddleBillingQuery? query,
        CancellationToken cancellationToken)
        => SendAsync<T>(new HttpMethod("PATCH"), requestUri, query, body, cancellationToken);

    /// <summary>Sends <c>DELETE</c> and reads a single-resource envelope.</summary>
    protected Task<PaddleBillingResponse<T>> DeleteAsync<T>(
        string requestUri,
        PaddleBillingQuery? query,
        CancellationToken cancellationToken)
        => SendAsync<T>(HttpMethod.Delete, requestUri, query, body: null, cancellationToken);

    /// <summary>Sends <c>DELETE</c> for an endpoint that returns no body.</summary>
    protected Task DeleteNoContentAsync(
        string requestUri,
        PaddleBillingQuery? query,
        CancellationToken cancellationToken)
        => ExecuteAsync(HttpMethod.Delete, requestUri, query, body: null, NoContent, cancellationToken);

    /// <summary>Sends <c>POST</c> and reads a paginated list envelope.</summary>
    protected Task<PaddleBillingListResponse<T>> PostListAsync<T>(
        string requestUri,
        object? body,
        PaddleBillingQuery? query,
        CancellationToken cancellationToken)
        => SendListAsync<T>(HttpMethod.Post, requestUri, query, body, cancellationToken);

    /// <summary>
    /// Escapes a resource id for use as one path segment. Rejects ids that are empty, whitespace,
    /// <c>.</c> or <c>..</c>: the URI parser would collapse those and send the request to a different endpoint.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is not a usable id.</exception>
    protected static string EscapePathSegment(string value, string paramName)
    {
        if (value is null)
        {
            throw new ArgumentNullException(paramName);
        }

        if (string.IsNullOrWhiteSpace(value) || value == "." || value == "..")
        {
            throw new ArgumentException($"'{value}' is not a valid id.", paramName);
        }

        return Uri.EscapeDataString(value);
    }

    /// <summary>Translates a non-success response into a typed exception.</summary>
    protected static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

#if NET8_0_OR_GREATER
        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#else
        var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
#endif
        var headerRequestId = ReadHeaderRequestId(response);
        var error = TryReadError(body);
        var requestId = headerRequestId ?? error.RequestId;
        var message = string.IsNullOrWhiteSpace(error.Detail)
            ? "The Paddle Billing API returned an error response."
            : error.Detail!;

        throw response.StatusCode switch
        {
            HttpStatusCode.BadRequest =>
                new PaddleBillingValidationException(message, error.Errors, body, requestId, error.Type, error.Code, error.DocumentationUrl),
            HttpStatusCode.Unauthorized =>
                new PaddleBillingAuthenticationException(message, body, requestId, error.Type, error.Code, error.DocumentationUrl),
            HttpStatusCode.Forbidden =>
                new PaddleBillingForbiddenException(message, body, requestId, error.Type, error.Code, error.DocumentationUrl),
            HttpStatusCode.NotFound =>
                new PaddleBillingNotFoundException(message, body, requestId, error.Type, error.Code, error.DocumentationUrl),
            HttpStatusCode.Conflict =>
                new PaddleBillingConflictException(message, body, requestId, error.Type, error.Code, error.DocumentationUrl),
            (HttpStatusCode)429 =>
                new PaddleBillingRateLimitException(message, ReadRetryAfter(response), body, requestId, error.Type, error.Code, error.DocumentationUrl),
            _ => new PaddleBillingApiException(response.StatusCode, message, body, requestId, error.Type, error.Code, error.DocumentationUrl),
        };
    }

    private Task<PaddleBillingResponse<T>> SendAsync<T>(
        HttpMethod method,
        string requestUri,
        PaddleBillingQuery? query,
        object? body,
        CancellationToken cancellationToken)
        => ExecuteAsync(method, requestUri, query, body, ReadOneAsync<T>, cancellationToken);

    private Task<PaddleBillingListResponse<T>> SendListAsync<T>(
        string requestUri,
        PaddleBillingQuery? query,
        CancellationToken cancellationToken)
        => SendListAsync<T>(HttpMethod.Get, requestUri, query, body: null, cancellationToken);

    private Task<PaddleBillingListResponse<T>> SendListAsync<T>(
        HttpMethod method,
        string requestUri,
        PaddleBillingQuery? query,
        object? body,
        CancellationToken cancellationToken)
        => ExecuteAsync(method, requestUri, query, body, ReadListAsync<T>, cancellationToken);

    /// <summary>
    /// Sends one request and reads its result, inside the call's tracing activity. Failures to get a response
    /// become <see cref="PaddleBillingTransportException"/>.
    /// </summary>
    private async Task<TResult> ExecuteAsync<TResult>(
        HttpMethod method,
        string requestUri,
        PaddleBillingQuery? query,
        object? body,
        Func<HttpResponseMessage, CancellationToken, Task<TResult>> read,
        CancellationToken cancellationToken)
    {
        using var activity = PaddleBillingTelemetry.StartCall(method, requestUri);
        try
        {
            using var response = await SendRawAsync(method, requestUri, query, body, cancellationToken).ConfigureAwait(false);
            PaddleBillingTelemetry.RecordResponse(activity, (int)response.StatusCode, ReadHeaderRequestId(response));
            await EnsureSuccessAsync(response, cancellationToken).ConfigureAwait(false);
            return await read(response, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (TransportFailure(ex, method, requestUri, cancellationToken) is { } transport)
        {
            PaddleBillingTelemetry.RecordFailure(activity, transport);
            throw transport;
        }
        catch (Exception ex)
        {
            PaddleBillingTelemetry.RecordFailure(activity, ex);
            throw;
        }
    }

    private static Task<bool> NoContent(HttpResponseMessage response, CancellationToken cancellationToken)
        => Task.FromResult(true);

    /// <summary>
    /// Wraps a failure to get a response as a <see cref="PaddleBillingTransportException"/>, or returns <c>null</c>
    /// to let the exception through: Paddle's own errors, and the caller's own cancellation.
    /// </summary>
    private static PaddleBillingTransportException? TransportFailure(
        Exception exception,
        HttpMethod method,
        string requestUri,
        CancellationToken cancellationToken)
    {
        // A leading slash matches the path the resilience add-on reports from the absolute request URI.
        var path = "/" + requestUri.TrimStart('/');
        return exception switch
        {
            PaddleBillingException => null,
            OperationCanceledException when cancellationToken.IsCancellationRequested => null,
            OperationCanceledException => new PaddleBillingTimeoutException(method, path, exception),
            HttpRequestException or IOException => new PaddleBillingTransportException(method, path, exception),
            _ => null,
        };
    }

    private async Task<HttpResponseMessage> SendRawAsync(
        HttpMethod method,
        string requestUri,
        PaddleBillingQuery? query,
        object? body,
        CancellationToken cancellationToken)
    {
        var uri = query is null ? requestUri : requestUri + query.ToQueryString();
        using var request = new HttpRequestMessage(method, uri);
        query?.ApplyHeaders(request);

        if (body is not null)
        {
            request.Content = CreateJsonContent(body);
        }

        return await HttpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Serializes the body before anything is sent, so a body the SDK cannot write fails here with a clear
    /// <see cref="ArgumentException"/> instead of partway through the request.
    /// </summary>
    private static ByteArrayContent CreateJsonContent(object body)
    {
        byte[] json;
        try
        {
            json = JsonSerializer.SerializeToUtf8Bytes(body, body.GetType(), PaddleBillingJsonOptions.Default);
        }
        catch (JsonException ex)
        {
            throw new ArgumentException(
                $"The {body.GetType().Name} request body could not be sent: {ex.Message} " +
                "If it came from a GET response, send a new object with only the values you want to change.",
                nameof(body),
                ex);
        }

        var content = new ByteArrayContent(json);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json") { CharSet = "utf-8" };
        return content;
    }

    private static async Task<PaddleBillingResponse<T>> ReadOneAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync(response, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(body))
        {
            throw NoData(response, body);
        }

        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            var requestId = ReadHeaderRequestId(response) ?? ReadMetaRequestId(root);
            var pagination = ReadPagination(root);

            // Every Paddle response with a body has a non-null data field.
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("data", out var data) ||
                data.ValueKind == JsonValueKind.Null ||
                data.Deserialize<T>(PaddleBillingJsonOptions.Default) is not { } value)
            {
                throw NoData(response, body);
            }

            return new PaddleBillingResponse<T>(value, requestId, pagination);
        }
        catch (JsonException ex)
        {
            throw UnreadableResponse(response, body, typeof(T), ex);
        }
    }

    private static PaddleBillingApiException NoData(HttpResponseMessage response, string body)
        => new(
            response.StatusCode,
            $"The Paddle Billing API returned {(int)response.StatusCode}, but the response has no data.",
            body,
            ReadHeaderRequestId(response));

    private static async Task<PaddleBillingListResponse<T>> ReadListAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync(response, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(body))
        {
            return new PaddleBillingListResponse<T>(Array.Empty<T>(), ReadHeaderRequestId(response), null);
        }

        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            var requestId = ReadHeaderRequestId(response) ?? ReadMetaRequestId(root);
            IReadOnlyList<T> data = Array.Empty<T>();

            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var dataElement) &&
                dataElement.ValueKind == JsonValueKind.Array)
            {
                data = dataElement.Deserialize<List<T>>(PaddleBillingJsonOptions.Default) ?? new List<T>();
            }

            return new PaddleBillingListResponse<T>(data, requestId, ReadPagination(root));
        }
        catch (JsonException ex)
        {
            throw UnreadableResponse(response, body, typeof(List<T>), ex);
        }
    }

    private static PaddleBillingApiException UnreadableResponse(
        HttpResponseMessage response,
        string body,
        Type expected,
        JsonException innerException)
        => new(
            response.StatusCode,
            $"The Paddle Billing API returned {(int)response.StatusCode}, but the response body could not be read as {expected.Name}.",
            body,
            ReadHeaderRequestId(response),
            innerException: innerException);

    private static PaddleBillingPageInfo? ReadPagination(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty("meta", out var meta) ||
            meta.ValueKind != JsonValueKind.Object ||
            !meta.TryGetProperty("pagination", out var pagination) ||
            pagination.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        int? perPage = null;
        string? next = null;
        var hasMore = false;
        int? estimatedTotal = null;

        if (pagination.TryGetProperty("per_page", out var perPageElement) &&
            perPageElement.ValueKind == JsonValueKind.Number &&
            perPageElement.TryGetInt32(out var perPageValue))
        {
            perPage = perPageValue;
        }

        if (pagination.TryGetProperty("next", out var nextElement) && nextElement.ValueKind == JsonValueKind.String)
        {
            next = nextElement.GetString();
        }

        if (pagination.TryGetProperty("has_more", out var hasMoreElement) &&
            (hasMoreElement.ValueKind is JsonValueKind.True or JsonValueKind.False))
        {
            hasMore = hasMoreElement.GetBoolean();
        }

        if (pagination.TryGetProperty("estimated_total", out var totalElement) &&
            totalElement.ValueKind == JsonValueKind.Number &&
            totalElement.TryGetInt32(out var totalValue))
        {
            estimatedTotal = totalValue;
        }

        return new PaddleBillingPageInfo(perPage, next, hasMore, estimatedTotal);
    }

    private static async Task<string> ReadBodyAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.Content.Headers.ContentLength == 0)
        {
            return string.Empty;
        }

#if NET8_0_OR_GREATER
        return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#else
        return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
#endif
    }

    private static string? ReadMetaRequestId(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty("meta", out var meta) ||
            meta.ValueKind != JsonValueKind.Object ||
            !meta.TryGetProperty("request_id", out var requestId) ||
            requestId.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        return requestId.GetString();
    }

    /// <summary>Reads <c>Retry-After</c> as either a number of seconds or an HTTP date.</summary>
    private static TimeSpan? ReadRetryAfter(HttpResponseMessage response)
    {
        var retryAfter = response.Headers.RetryAfter;
        if (retryAfter?.Delta is { } delta)
        {
            return delta;
        }

        if (retryAfter?.Date is { } date)
        {
            var wait = date - DateTimeOffset.UtcNow;
            return wait > TimeSpan.Zero ? wait : TimeSpan.Zero;
        }

        return null;
    }

    private static string? ReadHeaderRequestId(HttpResponseMessage response)
        => response.Headers.TryGetValues(RequestIdHeader, out var values) ? values.FirstOrDefault() : null;

    private static ParsedError TryReadError(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return default;
        }

        try
        {
            var parsed = JsonSerializer.Deserialize<ErrorEnvelope>(body, PaddleBillingJsonOptions.Default);
            if (parsed is null)
            {
                return default;
            }

            IReadOnlyList<PaddleBillingFieldError> errors = Array.Empty<PaddleBillingFieldError>();
            if (parsed.Error?.Errors is { Count: > 0 } items)
            {
                var list = new List<PaddleBillingFieldError>(items.Count);
                foreach (var item in items)
                {
                    list.Add(new PaddleBillingFieldError(item.Field, item.Message));
                }

                errors = list;
            }

            return new ParsedError(
                parsed.Error?.Type,
                parsed.Error?.Code,
                parsed.Error?.Detail,
                parsed.Error?.DocumentationUrl,
                parsed.Meta?.RequestId,
                errors);
        }
        catch (JsonException)
        {
            return default;
        }
    }

    private readonly struct ParsedError
    {
        public ParsedError(
            string? type,
            string? code,
            string? detail,
            string? documentationUrl,
            string? requestId,
            IReadOnlyList<PaddleBillingFieldError>? errors)
        {
            Type = type;
            Code = code;
            Detail = detail;
            DocumentationUrl = documentationUrl;
            RequestId = requestId;
            Errors = errors ?? Array.Empty<PaddleBillingFieldError>();
        }

        public string? Type { get; }
        public string? Code { get; }
        public string? Detail { get; }
        public string? DocumentationUrl { get; }
        public string? RequestId { get; }
        public IReadOnlyList<PaddleBillingFieldError> Errors { get; }
    }

    private sealed class ErrorEnvelope
    {
        public ErrorBody? Error { get; set; }
        public ErrorMeta? Meta { get; set; }
    }

    private sealed class ErrorMeta
    {
        public string? RequestId { get; set; }
    }

    private sealed class ErrorBody
    {
        public string? Type { get; set; }
        public string? Code { get; set; }
        public string? Detail { get; set; }
        public string? DocumentationUrl { get; set; }
        public List<ErrorItem>? Errors { get; set; }
    }

    private sealed class ErrorItem
    {
        public string? Field { get; set; }
        public string? Message { get; set; }
    }
}
