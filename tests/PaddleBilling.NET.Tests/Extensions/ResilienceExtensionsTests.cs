using PaddleBilling.NET.Extensions;
using PaddleBilling.NET.Interfaces.Clients;
using Microsoft.Extensions.DependencyInjection;

namespace PaddleBilling.NET.Tests.Extensions;

public class ResilienceExtensionsTests
{
    [Fact]
    public void AddPaddleBillingResilience_keeps_clients_resolvable()
    {
        var services = new ServiceCollection();
        services.AddPaddleBilling(options => options.ApiKey = "pdl_test");

        var result = services.AddPaddleBillingResilience();

        result.Should().BeSameAs(services);
        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<IPaddleBillingClient>().Should().NotBeNull();
        provider.GetRequiredService<IProductsClient>().Should().NotBeNull();
    }

    [Fact]
    public void AddPaddleBillingResilience_chains_from_AddPaddleBilling()
    {
        var services = new ServiceCollection();

        var builder = services
            .AddPaddleBilling(options => options.ApiKey = "pdl_test")
            .AddPaddleBillingResilience(options => options.Retry.MaxRetryAttempts = 5);

        builder.Should().NotBeNull();
        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<ICustomersClient>().Should().NotBeNull();
    }

    [Fact]
    public void AddPaddleBillingResilience_throws_for_null_services()
    {
        var act = () => ((IServiceCollection)null!).AddPaddleBillingResilience();

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void ResourceClientNames_covers_every_resource_client_interface()
    {
        var resourceInterfaces = typeof(IPaddleBillingClient).Assembly
            .GetExportedTypes()
            .Where(type => type.IsInterface
                && type.Namespace == "PaddleBilling.NET.Interfaces.Clients"
                && type != typeof(IPaddleBillingClient))
            .Select(type => type.Name)
            .ToArray();

        ServiceCollectionExtensions.ResourceClientNames.Should().BeEquivalentTo(resourceInterfaces);
    }
}
