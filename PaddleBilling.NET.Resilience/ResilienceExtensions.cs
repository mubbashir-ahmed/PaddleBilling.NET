using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;

namespace PaddleBilling.NET.Extensions;

/// <summary>
/// Opt-in Polly resilience for the SDK's HTTP clients, built on
/// <c>Microsoft.Extensions.Http.Resilience</c>.
/// </summary>
public static class ResilienceExtensions
{
    /// <summary>
    /// Adds the standard resilience pipeline — retry (exponential backoff + jitter), circuit
    /// breaker, total-request timeout, per-attempt timeout, and a concurrency limiter — to every
    /// Paddle Billing resource client, and only those clients. Call after <c>AddPaddleBilling(...)</c>.
    /// </summary>
    /// <remarks>
    /// <c>GET</c>, <c>HEAD</c>, and <c>OPTIONS</c> requests are retried on any transient failure.
    /// <c>POST</c>, <c>PATCH</c>, <c>PUT</c>, and <c>DELETE</c> requests are retried only when Paddle answers
    /// <c>429 Too Many Requests</c>, because Paddle rejects a rate-limited request before acting on it.
    /// A timeout or a <c>5xx</c> on those methods is not retried: Paddle may already have created the
    /// transaction, charge, or adjustment, and a retry could create it twice.
    /// This rule is applied after <paramref name="configure"/> runs, so it also wraps a custom
    /// <c>Retry.ShouldHandle</c>.
    /// </remarks>
    /// <param name="services">The service collection the SDK was registered into.</param>
    /// <param name="configure">Optional hook to tune the standard pipeline (retry counts, timeouts).</param>
    public static IServiceCollection AddPaddleBillingResilience(
        this IServiceCollection services,
        Action<HttpStandardResilienceOptions>? configure = null)
    {
        if (services is null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        foreach (var name in ServiceCollectionExtensions.HttpClientNames)
        {
            services.AddHttpClient(name).AddStandardResilienceHandler(options =>
            {
                configure?.Invoke(options);
                var shouldHandle = options.Retry.ShouldHandle;
                options.Retry.ShouldHandle = async args =>
                {
                    if (!await shouldHandle(args).ConfigureAwait(false))
                    {
                        return false;
                    }

                    var method = args.Context.GetRequestMessage()?.Method;
                    if (method is not null && (method == HttpMethod.Get || method == HttpMethod.Head || method == HttpMethod.Options))
                    {
                        return true;
                    }

                    return args.Outcome.Result?.StatusCode == (HttpStatusCode)429;
                };
            });
        }

        return services;
    }

    /// <summary>
    /// Fluent overload so resilience can be chained directly onto the result of <c>AddPaddleBilling(...)</c>.
    /// </summary>
    public static IHttpClientBuilder AddPaddleBillingResilience(
        this IHttpClientBuilder builder,
        Action<HttpStandardResilienceOptions>? configure = null)
    {
        if (builder is null)
        {
            throw new ArgumentNullException(nameof(builder));
        }

        builder.Services.AddPaddleBillingResilience(configure);
        return builder;
    }
}
