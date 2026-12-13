using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Configurations;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Interfaces.Extensions;
using PaddleBilling.NET.Interfaces.Services;
using PaddleBilling.NET.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace PaddleBilling.NET.Extensions;

/// <summary>
/// Entry-point DI extensions for wiring the Paddle Billing SDK into <see cref="IServiceCollection"/>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// The name of the one <see cref="HttpClient"/> every resource client uses. Add your own handlers with
    /// <c>services.AddHttpClient(HttpClientName)</c>, or call <see cref="IPaddleBillingBuilder.ConfigureHttpClients"/>
    /// on the result of <c>AddPaddleBilling(...)</c>.
    /// </summary>
    public const string HttpClientName = "PaddleBilling.NET";

    /// <summary>The SDK's <see cref="HttpClient"/> names. There is now only one, <see cref="HttpClientName"/>.</summary>
    [Obsolete("Every resource client now shares one HttpClient. Use HttpClientName. Will be removed in v0.4.0.")]
    public static IReadOnlyList<string> HttpClientNames { get; } = Array.AsReadOnly(new[] { HttpClientName });

    /// <summary>
    /// Registers the SDK with options bound from <see cref="IConfiguration"/>.
    /// </summary>
    /// <returns>A builder whose <see cref="IPaddleBillingBuilder.ConfigureHttpClients"/> applies to every resource client.</returns>
    public static IPaddleBillingBuilder AddPaddleBilling(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName = PaddleBillingOptions.SectionName)
    {
        if (services is null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        if (configuration is null)
        {
            throw new ArgumentNullException(nameof(configuration));
        }

        services.AddOptions<PaddleBillingOptions>()
            .Bind(configuration.GetSection(sectionName))
            .ValidateOnStart();

        return services.AddPaddleBillingCore();
    }

    /// <summary>
    /// Registers the SDK with imperatively configured options.
    /// </summary>
    /// <returns>A builder whose <see cref="IPaddleBillingBuilder.ConfigureHttpClients"/> applies to every resource client.</returns>
    public static IPaddleBillingBuilder AddPaddleBilling(
        this IServiceCollection services,
        Action<PaddleBillingOptions> configureOptions)
    {
        if (services is null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        if (configureOptions is null)
        {
            throw new ArgumentNullException(nameof(configureOptions));
        }

        services.AddOptions<PaddleBillingOptions>()
            .Configure(configureOptions)
            .ValidateOnStart();

        return services.AddPaddleBillingCore();
    }

    /// <summary>
    /// Registers only webhook verification, <see cref="IWebhookVerifier"/> and <see cref="IWebhookEventParser"/>, with options
    /// bound from <see cref="IConfiguration"/>. For an app that receives webhooks but doesn't call the API: no API key is
    /// needed, and <see cref="PaddleBillingOptions.WebhookSecret"/> is checked at startup.
    /// </summary>
    /// <returns>The same <see cref="IServiceCollection"/>, for chaining.</returns>
    public static IServiceCollection AddPaddleBillingWebhooks(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName = PaddleBillingOptions.SectionName)
    {
        if (services is null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        if (configuration is null)
        {
            throw new ArgumentNullException(nameof(configuration));
        }

        services.AddOptions<PaddleBillingOptions>()
            .Bind(configuration.GetSection(sectionName))
            .ValidateOnStart();

        return services.AddPaddleBillingWebhooksCore();
    }

    /// <summary>
    /// Registers only webhook verification, <see cref="IWebhookVerifier"/> and <see cref="IWebhookEventParser"/>, with
    /// imperatively configured options. For an app that receives webhooks but doesn't call the API: no API key is needed,
    /// and <see cref="PaddleBillingOptions.WebhookSecret"/> is checked at startup.
    /// </summary>
    /// <returns>The same <see cref="IServiceCollection"/>, for chaining.</returns>
    public static IServiceCollection AddPaddleBillingWebhooks(
        this IServiceCollection services,
        Action<PaddleBillingOptions> configureOptions)
    {
        if (services is null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        if (configureOptions is null)
        {
            throw new ArgumentNullException(nameof(configureOptions));
        }

        services.AddOptions<PaddleBillingOptions>()
            .Configure(configureOptions)
            .ValidateOnStart();

        return services.AddPaddleBillingWebhooksCore();
    }

    private static IServiceCollection AddPaddleBillingWebhooksCore(this IServiceCollection services)
    {
        services.TryAddSingleton<PaddleBillingWebhooksMarker>();
        AddValidator(services);
        services.TryAddSingleton<IWebhookVerifier, WebhookVerifier>();
        services.TryAddSingleton<IWebhookEventParser, WebhookEventParser>();
        return services;
    }

    // One validator for both registrations, so an app that calls both sees each problem once.
    private static void AddValidator(IServiceCollection services)
        => services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<PaddleBillingOptions>, PaddleBillingOptionsValidator>(
            serviceProvider => new PaddleBillingOptionsValidator(
                api: serviceProvider.GetService<PaddleBillingMarker>() is not null,
                webhooks: serviceProvider.GetService<PaddleBillingWebhooksMarker>() is not null)));

    private static PaddleBillingBuilder AddPaddleBillingCore(this IServiceCollection services)
    {
        // A second AddPaddleBilling call still applies its options, but must not add the HTTP handlers again.
        if (services.Any(descriptor => descriptor.ServiceType == typeof(PaddleBillingMarker)))
        {
            return new PaddleBillingBuilder(services);
        }

        services.AddSingleton<PaddleBillingMarker>();

        AddValidator(services);

        services.AddTransient<PaddleBillingAuthenticationHandler>();
        services.AddTransient<PaddleBillingUserAgentHandler>();

        // TryAdd keeps a service the app registered first.
        services.TryAddSingleton<IWebhookVerifier, WebhookVerifier>();
        services.TryAddSingleton<IWebhookEventParser, WebhookEventParser>();

        // Transient, like the resource clients they hold. A singleton would keep one HttpClient for the life of
        // the app, so IHttpClientFactory could never rotate handlers (and pick up DNS changes).
        services.TryAddTransient<IPaddleBillingService, PaddleBillingService>();
        services.TryAddTransient<IPaddleBillingClient, PaddleBillingClient>();

        // One named client for every resource: one handler chain, one connection pool, and with resilience one
        // circuit breaker. Its name can't collide with an app's own typed clients, unlike interface names did.
        services.AddHttpClient(HttpClientName, ConfigureClient)
            .AddHttpMessageHandler<PaddleBillingAuthenticationHandler>()
            .AddHttpMessageHandler<PaddleBillingUserAgentHandler>();

        GeneratedResourceClients.Register(services);
        return new PaddleBillingBuilder(services);
    }

    private static void ConfigureClient(IServiceProvider serviceProvider, HttpClient httpClient)
    {
        // CurrentValue, like the auth handler and webhook verifier, so a reloaded configuration reaches new clients.
        var options = serviceProvider.GetRequiredService<IOptionsMonitor<PaddleBillingOptions>>().CurrentValue;
        httpClient.BaseAddress = options.ResolveBaseAddress();
        httpClient.Timeout = options.Timeout;
    }

    private sealed class PaddleBillingMarker
    {
    }

    private sealed class PaddleBillingWebhooksMarker
    {
    }
}
