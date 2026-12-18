using PaddleBilling.NET.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace PaddleBilling.NET.Interfaces.Extensions;

/// <summary>
/// Returned by <c>AddPaddleBilling(...)</c>. Configures the HTTP client that every resource client shares.
/// </summary>
public interface IPaddleBillingBuilder
{
    /// <summary>The service collection the SDK was registered into.</summary>
    IServiceCollection Services { get; }

    /// <summary>
    /// Runs <paramref name="configure"/> on the SDK's named <see cref="HttpClient"/>
    /// (<see cref="ServiceCollectionExtensions.HttpClientName"/>), so a handler, primary handler, or other setting
    /// applies to every resource client, for example
    /// <c>.ConfigureHttpClients(b => b.AddHttpMessageHandler&lt;LoggingHandler&gt;())</c>.
    /// </summary>
    /// <param name="configure">Called once, with the <see cref="IHttpClientBuilder"/> for the SDK's client.</param>
    IPaddleBillingBuilder ConfigureHttpClients(Action<IHttpClientBuilder> configure);
}
