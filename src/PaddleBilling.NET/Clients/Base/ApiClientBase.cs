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
        => SendListAsync<T>(HttpMethod.Get, requestUri, query, body: null, cancellationToken);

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

        var body = await ReadStringAsync(response, cancellationToken).ConfigureAwait(false);
        var error = ReadError(response, body);
        var message = string.IsNullOrWhiteSpace(error.Detail)
            ? "The Paddle Billing API returned an error response."
            : error.Detail!;

        throw response.StatusCode switch
        {
            HttpStatusCode.BadRequest => new PaddleBillingValidationException(message, error),
            HttpStatusCode.Unauthorized => new PaddleBillingAuthenticationException(message, error),
            HttpStatusCode.Forbidden => new PaddleBillingForbiddenException(message, error),
            HttpStatusCode.NotFound => new PaddleBillingNotFoundException(message, error),
            HttpStatusCode.Conflict => new PaddleBillingConflictException(message, error),
            (HttpStatusCode)429 => new PaddleBillingRateLimitException(message, ReadRetryAfter(response), error),
            _ => new PaddleBillingApiException(response.StatusCode, message, error),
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
        var envelope = await ReadEnvelopeAsync<T>(response, cancellationToken).ConfigureAwait(false);

        // Every Paddle response with a body has a non-null data field.
        if (envelope is null || envelope.Data is not { } data)
        {
            throw await NoDataAsync(response, envelope, cancellationToken).ConfigureAwait(false);
        }

        return new PaddleBillingResponse<T>(data, RequestId(response, envelope), envelope.Meta?.Pagination);
    }

    private static async Task<PaddleBillingListResponse<T>> ReadListAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var envelope = await ReadEnvelopeAsync<List<T>>(response, cancellationToken).ConfigureAwait(false);
        return new PaddleBillingListResponse<T>(
            (IReadOnlyList<T>?)envelope?.Data ?? Array.Empty<T>(),
            RequestId(response, envelope),
            envelope?.Meta?.Pagination);
    }

    /// <summary>
    /// Deserializes the body straight from the response stream. Returns <c>null</c> for an empty or
    /// whitespace body. The body is only read as a string when it cannot be deserialized, so the
    /// exception can carry it.
    /// </summary>
    private static async Task<Envelope<T>?> ReadEnvelopeAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.Content.Headers.ContentLength == 0)
        {
            return null;
        }

        try
        {
            using var stream = await ReadStreamAsync(response, cancellationToken).ConfigureAwait(false);
            return await JsonSerializer
                .DeserializeAsync<Envelope<T>>(stream, PaddleBillingJsonOptions.Default, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (JsonException ex)
        {
            // The content is buffered, so it can be read again.
            var body = await ReadStringAsync(response, cancellationToken).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(body))
            {
                return null;
            }

            throw UnreadableResponse(response, body, typeof(T), ex);
        }
    }

    private static async Task<PaddleBillingApiException> NoDataAsync<T>(
        HttpResponseMessage response,
        Envelope<T>? envelope,
        CancellationToken cancellationToken)
    {
        var body = response.Content.Headers.ContentLength == 0
            ? string.Empty
            : await ReadStringAsync(response, cancellationToken).ConfigureAwait(false);
        return new PaddleBillingApiException(
            response.StatusCode,
            $"The Paddle Billing API returned {(int)response.StatusCode}, but the response has no data.",
            new PaddleBillingErrorInfo(requestId: RequestId(response, envelope), rawResponseBody: body));
    }

    private static PaddleBillingApiException UnreadableResponse(
        HttpResponseMessage response,
        string body,
        Type expected,
        JsonException innerException)
        => new(
            response.StatusCode,
            $"The Paddle Billing API returned {(int)response.StatusCode}, but the response body could not be read as {expected.Name}.",
            new PaddleBillingErrorInfo(requestId: ReadHeaderRequestId(response), rawResponseBody: body),
            innerException);

    private static string? RequestId<T>(HttpResponseMessage response, Envelope<T>? envelope)
        => ReadHeaderRequestId(response) ?? envelope?.Meta?.RequestId;

    private static Task<Stream> ReadStreamAsync(HttpResponseMessage response, CancellationToken cancellationToken)
#if NET8_0_OR_GREATER
        => response.Content.ReadAsStreamAsync(cancellationToken);
#else
        => response.Content.ReadAsStreamAsync();
#endif

    private static Task<string> ReadStringAsync(HttpResponseMessage response, CancellationToken cancellationToken)
#if NET8_0_OR_GREATER
        => response.Content.ReadAsStringAsync(cancellationToken);
#else
        => response.Content.ReadAsStringAsync();
#endif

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

    /// <summary>Reads Paddle's error envelope. A body that is not one still gives the raw body and header request id.</summary>
    private static PaddleBillingErrorInfo ReadError(HttpResponseMessage response, string body)
    {
        ErrorEnvelope? parsed = null;
        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                parsed = JsonSerializer.Deserialize<ErrorEnvelope>(body, PaddleBillingJsonOptions.Default);
            }
            catch (JsonException)
            {
            }
        }

        var error = parsed?.Error;
        IReadOnlyList<PaddleBillingFieldError>? errors = error?.Errors?
            .Select(item => new PaddleBillingFieldError(item.Field, item.Message))
            .ToList();

        return new PaddleBillingErrorInfo(
            error?.Type,
            error?.Code,
            error?.Detail,
            error?.DocumentationUrl,
            ReadHeaderRequestId(response) ?? parsed?.Meta?.RequestId,
            errors,
            body);
    }

    private sealed class Envelope<T>
    {
        public T? Data { get; set; }
        public EnvelopeMeta? Meta { get; set; }
    }

    private sealed class EnvelopeMeta
    {
        public string? RequestId { get; set; }
        public PaddleBillingPageInfo? Pagination { get; set; }
    }

    private sealed class ErrorEnvelope
    {
        public ErrorBody? Error { get; set; }
        public EnvelopeMeta? Meta { get; set; }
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
