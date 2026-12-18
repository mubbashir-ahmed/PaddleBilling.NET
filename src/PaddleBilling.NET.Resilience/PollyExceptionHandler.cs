using PaddleBilling.NET.Exceptions;
using Polly;
using Polly.Timeout;

namespace PaddleBilling.NET.Extensions;

/// <summary>
/// Sits outside the resilience pipeline and turns Polly's own exceptions into the SDK's, so callers catch
/// <see cref="PaddleBillingTransportException"/> instead of types from a package they never referenced.
/// </summary>
internal sealed class PollyExceptionHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
        catch (TimeoutRejectedException ex)
        {
            throw new PaddleBillingTimeoutException(request.Method, Path(request), ex);
        }
        catch (ExecutionRejectedException ex)
        {
            // An open circuit breaker (BrokenCircuitException) or a full concurrency limiter (RateLimiterRejectedException).
            throw new PaddleBillingTransportException(
                request.Method,
                Path(request),
                ex,
                $"{request.Method} {Path(request)} was not sent: the resilience pipeline rejected it ({ex.Message})");
        }
    }

    private static string Path(HttpRequestMessage request) => request.RequestUri?.AbsolutePath ?? string.Empty;
}
