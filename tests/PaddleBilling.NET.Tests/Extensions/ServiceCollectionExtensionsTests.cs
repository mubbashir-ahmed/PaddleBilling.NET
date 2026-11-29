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
}
