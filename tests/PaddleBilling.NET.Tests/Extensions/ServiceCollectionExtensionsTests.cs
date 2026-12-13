using PaddleBilling.NET.Configurations;
using PaddleBilling.NET.Extensions;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace PaddleBilling.NET.Tests.Extensions;

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddPaddleBilling_with_action_resolves_the_root_client()
    {
        var services = new ServiceCollection();
        services.AddPaddleBilling(options => options.ApiKey = "pdl_test");

        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IPaddleBillingClient>().Should().NotBeNull();
        provider.GetRequiredService<IPaddleBillingService>().Should().NotBeNull();
        provider.GetRequiredService<IWebhookVerifier>().Should().NotBeNull();
        provider.GetRequiredService<IWebhookEventParser>().Should().NotBeNull();
    }

    [Fact]
    public void AddPaddleBilling_with_configuration_binds_options()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PaddleBilling:ApiKey"] = "from-config",
                ["PaddleBilling:Timeout"] = "00:01:30",
                ["PaddleBilling:Environment"] = "Sandbox",
            })
            .Build();

        var services = new ServiceCollection();
        services.AddPaddleBilling(configuration);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<PaddleBillingOptions>>().Value;

        options.ApiKey.Should().Be("from-config");
        options.Timeout.Should().Be(TimeSpan.FromSeconds(90));
        options.Environment.Should().Be(PaddleBillingEnvironment.Sandbox);
    }

    [Fact]
    public void AddPaddleBillingWebhooks_registers_only_the_webhook_services_and_needs_no_key()
    {
        var services = new ServiceCollection();
        services.AddPaddleBillingWebhooks(options => options.WebhookSecret = "pdl_ntfset_1");

        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IOptions<PaddleBillingOptions>>().Value.WebhookSecret.Should().Be("pdl_ntfset_1");
        provider.GetRequiredService<IWebhookVerifier>().Should().NotBeNull();
        provider.GetRequiredService<IWebhookEventParser>().Should().NotBeNull();
        provider.GetService<IPaddleBillingClient>().Should().BeNull();
        provider.GetService<IHttpClientFactory>().Should().BeNull();
    }

    [Fact]
    public void AddPaddleBillingWebhooks_rejects_a_missing_secret()
    {
        var services = new ServiceCollection();
        services.AddPaddleBillingWebhooks(_ => { });

        using var provider = services.BuildServiceProvider();
        var act = () => provider.GetRequiredService<IOptions<PaddleBillingOptions>>().Value;

        act.Should().Throw<OptionsValidationException>()
            .Which.Failures.Should().ContainSingle().Which.Should().Contain(nameof(PaddleBillingOptions.WebhookSecret));
    }

    [Fact]
    public void AddPaddleBillingWebhooks_with_configuration_binds_options()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["PaddleBilling:WebhookSecret"] = "from-config" })
            .Build();

        var services = new ServiceCollection();
        services.AddPaddleBillingWebhooks(configuration);

        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IOptions<PaddleBillingOptions>>().Value.WebhookSecret.Should().Be("from-config");
    }

    [Fact]
    public void Both_registrations_need_the_key_and_the_secret_and_report_each_once()
    {
        var services = new ServiceCollection();
        services.AddPaddleBilling(_ => { });
        services.AddPaddleBillingWebhooks(_ => { });

        using var provider = services.BuildServiceProvider();
        var act = () => provider.GetRequiredService<IOptions<PaddleBillingOptions>>().Value;

        var failures = act.Should().Throw<OptionsValidationException>().Which.Failures.ToList();
        failures.Should().HaveCount(2);
        failures.Should().ContainSingle(failure => failure.Contains(nameof(PaddleBillingOptions.ApiKey)));
        failures.Should().ContainSingle(failure => failure.Contains(nameof(PaddleBillingOptions.WebhookSecret)));
        services.Count(descriptor => descriptor.ServiceType == typeof(IValidateOptions<PaddleBillingOptions>)).Should().Be(1);
    }

    [Fact]
    public void AddPaddleBilling_alone_does_not_need_the_webhook_secret()
    {
        var services = new ServiceCollection();
        services.AddPaddleBilling(options => options.ApiKey = "pdl_test");

        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IOptions<PaddleBillingOptions>>().Value.WebhookSecret.Should().BeNull();
    }
}
