using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Configurations;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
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
    /// The <see cref="HttpClient"/> names under which the SDK registers its typed resource clients.
    /// A typed client's name is its interface name, for example <c>IProductsClient</c>. Use these to add your own
    /// handlers with <c>services.AddHttpClient(name)</c>; <c>PaddleBilling.NET.Resilience</c> uses them too.
    /// </summary>
    public static IReadOnlyList<string> HttpClientNames => GeneratedResourceClients.Names;

    /// <summary>
    /// Registers the SDK with options bound from <see cref="IConfiguration"/>.
    /// </summary>
    public static IHttpClientBuilder AddPaddleBilling(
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
    public static IHttpClientBuilder AddPaddleBilling(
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

    private static IHttpClientBuilder AddPaddleBillingCore(this IServiceCollection services)
    {
        services.TryAddEnumerable(ServiceDescriptor
            .Singleton<IValidateOptions<PaddleBillingOptions>, PaddleBillingOptionsValidator>());

        services.AddTransient<PaddleBillingAuthenticationHandler>();
        services.AddTransient<PaddleBillingUserAgentHandler>();

        services.AddSingleton<IWebhookVerifier, WebhookVerifier>();
        services.AddSingleton<IWebhookEventParser, WebhookEventParser>();
        services.AddSingleton<IPaddleBillingService, PaddleBillingService>();
        services.AddSingleton<IPaddleBillingClient, PaddleBillingClient>();

        return GeneratedResourceClients.Register(services, ConfigureClient);
    }

    private static void ConfigureClient(IServiceProvider serviceProvider, HttpClient httpClient)
    {
        var options = serviceProvider.GetRequiredService<IOptions<PaddleBillingOptions>>().Value;
        httpClient.BaseAddress = options.ResolveBaseAddress();
        httpClient.Timeout = options.Timeout;
    }
}
