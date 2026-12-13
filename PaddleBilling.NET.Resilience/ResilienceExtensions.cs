using System.Net;
using PaddleBilling.NET.Interfaces.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Http.Resilience;
using Polly;

namespace PaddleBilling.NET.Extensions;

/// <summary>
/// Opt-in Polly resilience for the SDK's HTTP clients, built on
/// <c>Microsoft.Extensions.Http.Resilience</c>.
/// </summary>
public static class ResilienceExtensions
{
    // POST and PATCH endpoints that only calculate a result and change nothing, so retrying them is safe.
    private static readonly string[] ReadOnlyPathSuffixes =
    {
        "/preview",           // transactions/preview, subscriptions/{id}/preview, subscriptions/{id}/charge/preview
        "/pricing-preview",
        "/metrics/explore",
    };

    /// <summary>
    /// Adds the standard resilience pipeline — retry (exponential backoff + jitter), circuit
    /// breaker, total-request timeout, per-attempt timeout, and a concurrency limiter — to the one
    /// <see cref="HttpClient"/> every Paddle Billing resource client shares
    /// (<see cref="ServiceCollectionExtensions.HttpClientName"/>), and only that client.
    /// Call once, before or after <c>AddPaddleBilling(...)</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <c>GET</c>, <c>HEAD</c>, and <c>OPTIONS</c> requests, and the read-only preview endpoints
    /// (<c>pricing-preview</c>, <c>transactions/preview</c>, the subscription previews, and <c>metrics/explore</c>),
    /// are retried on any transient failure.
    /// Other <c>POST</c>, <c>PATCH</c>, <c>PUT</c>, and <c>DELETE</c> requests are retried only when Paddle answers
    /// <c>429 Too Many Requests</c>, because Paddle rejects a rate-limited request before acting on it.
    /// A timeout or a <c>5xx</c> on those requests is not retried: Paddle may already have created the
    /// transaction, charge, or adjustment, and a retry could create it twice.
    /// This rule is applied after <paramref name="configure"/> runs, so it also wraps a custom
    /// <c>Retry.ShouldHandle</c>.
    /// </para>
    /// <para>
    /// The pipeline's <c>TotalRequestTimeout</c> replaces <c>PaddleBillingOptions.Timeout</c>: the SDK's
    /// <see cref="HttpClient.Timeout"/> is turned off so it cannot cut a retrying request short.
    /// </para>
    /// <para>
    /// A pipeline timeout throws <c>PaddleBillingTimeoutException</c>, and an open circuit breaker or a full
    /// concurrency limiter throws <c>PaddleBillingTransportException</c>, instead of Polly's own exceptions.
    /// </para>
    /// </remarks>
    /// <param name="services">The service collection the SDK was registered into.</param>
    /// <param name="configure">Optional hook to tune the standard pipeline (retry counts, timeouts).</param>
    /// <exception cref="InvalidOperationException">Resilience was already added. A second pipeline would multiply the retries.</exception>
    public static IServiceCollection AddPaddleBillingResilience(
        this IServiceCollection services,
        Action<HttpStandardResilienceOptions>? configure = null)
    {
        if (services is null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        if (services.Any(descriptor => descriptor.ServiceType == typeof(PaddleBillingResilienceMarker)))
        {
            throw new InvalidOperationException("AddPaddleBillingResilience has already been called. Call it once, and tune the pipeline with its configure argument.");
        }

        services.AddSingleton<PaddleBillingResilienceMarker>();

        // PostConfigure runs last, so this wins even when AddPaddleBilling, which sets the timeout, is called later.
        services.PostConfigure<HttpClientFactoryOptions>(ServiceCollectionExtensions.HttpClientName, options =>
            options.HttpClientActions.Add(client => client.Timeout = Timeout.InfiniteTimeSpan));

        // Added first, so it sits outside the pipeline and sees Polly's exceptions after the last retry.
        services.AddHttpClient(ServiceCollectionExtensions.HttpClientName)
            .AddHttpMessageHandler(() => new PollyExceptionHandler())
            .AddStandardResilienceHandler(options =>
            {
                configure?.Invoke(options);
                var shouldHandle = options.Retry.ShouldHandle;
                options.Retry.ShouldHandle = async args =>
                {
                    if (!await shouldHandle(args).ConfigureAwait(false))
                    {
                        return false;
                    }

                    var request = args.Context.GetRequestMessage();
                    if (request is not null && IsSafeToRetry(request))
                    {
                        return true;
                    }

                    return args.Outcome.Result?.StatusCode == (HttpStatusCode)429;
                };
            });

        return services;
    }

    /// <summary>
    /// Fluent overload so resilience can be chained directly onto the result of <c>AddPaddleBilling(...)</c>.
    /// </summary>
    /// <inheritdoc cref="AddPaddleBillingResilience(IServiceCollection, Action{HttpStandardResilienceOptions}?)" path="/remarks"/>
    public static IPaddleBillingBuilder AddPaddleBillingResilience(
        this IPaddleBillingBuilder builder,
        Action<HttpStandardResilienceOptions>? configure = null)
    {
        if (builder is null)
        {
            throw new ArgumentNullException(nameof(builder));
        }

        builder.Services.AddPaddleBillingResilience(configure);
        return builder;
    }

    private static bool IsSafeToRetry(HttpRequestMessage request)
    {
        var method = request.Method;
        if (method == HttpMethod.Get || method == HttpMethod.Head || method == HttpMethod.Options)
        {
            return true;
        }

        if (method != HttpMethod.Post && method.Method != "PATCH")
        {
            return false;
        }

        var path = request.RequestUri is { IsAbsoluteUri: true } uri ? uri.AbsolutePath : request.RequestUri?.OriginalString;
        if (path is null)
        {
            return false;
        }

        var query = path.IndexOf('?');
        if (query >= 0)
        {
            path = path.Substring(0, query);
        }

        path = path.TrimEnd('/');
        foreach (var suffix in ReadOnlyPathSuffixes)
        {
            if (path.EndsWith(suffix, StringComparison.OrdinalIgnoreCase) ||
                ("/" + path).EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private sealed class PaddleBillingResilienceMarker
    {
    }
}
