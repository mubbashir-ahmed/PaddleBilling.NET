using System.Net;
using PaddleBilling.NET.Extensions;
using PaddleBilling.NET.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;

// The app's own types live in their own namespace, with the same simple names as SDK types.
namespace PaddleBilling.NET.Tests.Extensions.HostApp;

public interface IProductsClient
{
    Task<HttpResponseMessage> PingAsync();
}

public sealed class ProductsClient : IProductsClient
{
    private readonly HttpClient _httpClient;

    public ProductsClient(HttpClient httpClient) => _httpClient = httpClient;

    public Task<HttpResponseMessage> PingAsync() => _httpClient.GetAsync("https://example.test/ping");
}

/// <summary>
/// A typed client is named after its type without the namespace, so an app's <c>IProductsClient</c> used to share
/// the SDK's client name: startup failed, and the app's client could pick up the SDK's handlers.
/// </summary>
public class HostAppClientNameTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void An_app_client_named_like_an_SDK_interface_resolves_next_to_the_SDK(bool appFirst)
    {
        var services = new ServiceCollection();
        if (appFirst)
        {
            services.AddHttpClient<IProductsClient, ProductsClient>();
        }

        services.AddPaddleBilling(options => options.ApiKey = "pdl_test");
        if (!appFirst)
        {
            services.AddHttpClient<IProductsClient, ProductsClient>();
        }

        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IProductsClient>().Should().BeOfType<ProductsClient>();
        provider.GetRequiredService<PaddleBilling.NET.Interfaces.Clients.IProductsClient>()
            .Should().BeOfType<PaddleBilling.NET.Clients.ProductsClient>();
    }

    [Fact]
    public async Task An_app_client_named_like_an_SDK_interface_gets_no_Paddle_headers()
    {
        var stub = new StubHttpMessageHandler().Enqueue(HttpStatusCode.OK, "{}");
        var services = new ServiceCollection();
        services.AddPaddleBilling(options => options.ApiKey = "pdl_test");
        services.AddHttpClient<IProductsClient, ProductsClient>().ConfigurePrimaryHttpMessageHandler(() => stub);
        using var provider = services.BuildServiceProvider();

        await provider.GetRequiredService<IProductsClient>().PingAsync();

        var request = stub.Requests.Should().ContainSingle().Subject;
        request.Headers.Authorization.Should().BeNull();
        request.Headers.Contains("Paddle-Version").Should().BeFalse();
    }
}
