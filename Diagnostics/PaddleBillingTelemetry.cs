using System.Diagnostics;
using System.Reflection;
using PaddleBilling.NET.Exceptions;

namespace PaddleBilling.NET.Diagnostics;

/// <summary>
/// Tracing for SDK calls. Each call to Paddle starts an <see cref="Activity"/> named like
/// <c>Paddle GET customers/{id}</c>, with Paddle's <c>Request-Id</c> as <c>paddle.request_id</c> and, on failure,
/// <c>paddle.error_code</c> and <c>error.type</c>. It costs nothing until something listens.
/// </summary>
/// <example>
/// With OpenTelemetry:
/// <code>
/// builder.Services.AddOpenTelemetry().WithTracing(tracing => tracing
///     .AddSource(PaddleBillingTelemetry.SourceName)
///     .AddHttpClientInstrumentation());
/// </code>
/// </example>
public static class PaddleBillingTelemetry
{
    /// <summary>The <see cref="ActivitySource"/> name to listen to: <c>PaddleBilling.NET</c>.</summary>
    public const string SourceName = "PaddleBilling.NET";

    internal static readonly ActivitySource Source = new(SourceName, Version());

    /// <summary>Starts the activity for one call, or returns <c>null</c> when nothing is listening.</summary>
    internal static Activity? StartCall(HttpMethod method, string requestUri)
    {
        if (!Source.HasListeners())
        {
            return null;
        }

        var route = Route(requestUri);
        var activity = Source.StartActivity($"Paddle {method.Method} {route}", ActivityKind.Client);
        activity?.SetTag("http.request.method", method.Method);
        activity?.SetTag("url.template", route);
        return activity;
    }

    /// <summary>Records the response's status code and Paddle request id.</summary>
    internal static void RecordResponse(Activity? activity, int statusCode, string? requestId)
    {
        if (activity is null)
        {
            return;
        }

        activity.SetTag("http.response.status_code", statusCode);
        if (requestId is not null)
        {
            activity.SetTag("paddle.request_id", requestId);
        }
    }

    /// <summary>Marks the activity failed, with Paddle's error details when Paddle answered.</summary>
    internal static void RecordFailure(Activity? activity, Exception exception)
    {
        if (activity is null)
        {
            return;
        }

        activity.SetStatus(ActivityStatusCode.Error, exception.Message);
        activity.SetTag("error.type", exception.GetType().FullName);
        if (exception is PaddleBillingApiException api)
        {
            activity.SetTag("http.response.status_code", (int)api.StatusCode);
            if (api.RequestId is not null)
            {
                activity.SetTag("paddle.request_id", api.RequestId);
            }

            if (api.ErrorCode is not null)
            {
                activity.SetTag("paddle.error_code", api.ErrorCode);
            }
        }
    }

    /// <summary>
    /// Replaces ids in a relative path with <c>{id}</c>, so <c>customers/ctm_01h/addresses</c> becomes
    /// <c>customers/{id}/addresses</c>. Paddle's fixed path segments are lowercase letters and hyphens only,
    /// so any other segment is an id. Keeps span names few, and keeps ids out of them.
    /// </summary>
    internal static string Route(string requestUri)
    {
        var path = requestUri;
        var query = path.IndexOf('?');
        if (query >= 0)
        {
            path = path.Substring(0, query);
        }

        var segments = path.Trim('/').Split('/');
        for (var i = 0; i < segments.Length; i++)
        {
            if (!IsFixedSegment(segments[i]))
            {
                segments[i] = "{id}";
            }
        }

        return string.Join("/", segments);
    }

    private static bool IsFixedSegment(string segment)
    {
        if (segment.Length == 0)
        {
            return false;
        }

        foreach (var c in segment)
        {
            if (c is not ((>= 'a' and <= 'z') or '-'))
            {
                return false;
            }
        }

        return true;
    }

    private static string? Version()
    {
        var version = typeof(PaddleBillingTelemetry).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        var build = version?.IndexOf('+') ?? -1;
        return build >= 0 ? version!.Substring(0, build) : version;
    }
}
