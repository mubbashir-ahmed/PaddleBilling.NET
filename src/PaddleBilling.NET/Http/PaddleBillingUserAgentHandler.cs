using System.Reflection;
using PaddleBilling.NET.Configurations;
using Microsoft.Extensions.Options;

namespace PaddleBilling.NET.Http;

/// <summary>
/// Sets a stable <c>User-Agent</c> so requests can be identified in Paddle logs.
/// </summary>
internal sealed class PaddleBillingUserAgentHandler : DelegatingHandler
{
    private static readonly string DefaultUserAgent = BuildDefaultUserAgent();

    private readonly IOptionsMonitor<PaddleBillingOptions> _options;

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingUserAgentHandler"/> class.</summary>
    public PaddleBillingUserAgentHandler(IOptionsMonitor<PaddleBillingOptions> options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <inheritdoc />
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var userAgent = _options.CurrentValue.UserAgent ?? DefaultUserAgent;

        if (request.Headers.UserAgent.Count == 0)
        {
            request.Headers.UserAgent.ParseAdd(userAgent);
        }

        return base.SendAsync(request, cancellationToken);
    }

    private static string BuildDefaultUserAgent()
    {
        var assembly = typeof(PaddleBillingUserAgentHandler).Assembly;
        var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? assembly.GetName().Version?.ToString()
            ?? "0.0.0";

        var plus = version.IndexOf('+');
        if (plus >= 0)
        {
            version = version.Substring(0, plus);
        }

        return "PaddleBilling.NET/" + version;
    }
}
