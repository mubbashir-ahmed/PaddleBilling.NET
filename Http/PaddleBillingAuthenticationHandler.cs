using System.Net.Http.Headers;
using PaddleBilling.NET.Configurations;
using Microsoft.Extensions.Options;

namespace PaddleBilling.NET.Http;

/// <summary>
/// Attaches the bearer token, <c>Accept</c>, <c>Content-Type</c>, and <c>Paddle-Version</c> headers.
/// </summary>
internal sealed class PaddleBillingAuthenticationHandler : DelegatingHandler
{
    private readonly IOptionsMonitor<PaddleBillingOptions> _options;

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingAuthenticationHandler"/> class.</summary>
    public PaddleBillingAuthenticationHandler(IOptionsMonitor<PaddleBillingOptions> options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <inheritdoc />
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var options = _options.CurrentValue;

        request.Headers.Authorization ??= new AuthenticationHeaderValue("Bearer", options.ApiKey);

        if (!request.Headers.Accept.Any(header => header.MediaType == "application/json"))
        {
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        if (!request.Headers.Contains("Paddle-Version"))
        {
            request.Headers.TryAddWithoutValidation("Paddle-Version", options.ApiVersion);
        }

        if (request.Content is not null && request.Content.Headers.ContentType is null)
        {
            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        }

        return base.SendAsync(request, cancellationToken);
    }
}
