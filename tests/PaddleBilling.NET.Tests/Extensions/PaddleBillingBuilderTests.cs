using System.Net;
using PaddleBilling.NET.Configurations;
using PaddleBilling.NET.Extensions;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Interfaces.Services;
using PaddleBilling.NET.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace PaddleBilling.NET.Tests.Extensions;

public class PaddleBillingBuilderTests
{
    private const string ListEnvelope = """{"data":[],"meta":{"request_id":"req_1","pagination":{"per_page":1,"has_more":false}}}""";

    [Fact]
    public async Task ConfigureHttpClients_reaches_every_resource_client()
    {
        var counter = new CountingHandler();
        var stub = new StubHttpMessageHandler()
            .EnqueueJson(HttpStatusCode.OK, ListEnvelope)
            .EnqueueJson(HttpStatusCode.OK, ListEnvelope)
            .EnqueueJson(HttpStatusCode.OK, ListEnvelope);
        var services = new ServiceCollection();
        services
            .AddPaddleBilling(options => options.ApiKey = "pdl_test")
            .ConfigureHttpClients(builder => builder
                .AddHttpMessageHandler(() => new CountingDelegatingHandler(counter))
                .ConfigurePrimaryHttpMessageHandler(() => stub));

        using var provider = services.BuildServiceProvider();

        await provider.GetRequiredService<IProductsClient>().ListAsync();
        await provider.GetRequiredService<ICustomersClient>().ListAsync();
        await provider.GetRequiredService<IVerificationsClient>().ListAsync();

        counter.Count.Should().Be(3);
    }

    [Fact]
    public void Root_client_is_not_shared_between_resolutions()
    {
        var services = new ServiceCollection();
        services.AddPaddleBilling(options => options.ApiKey = "pdl_test");
        using var provider = services.BuildServiceProvider();

        var first = provider.GetRequiredService<IPaddleBillingClient>();
        var second = provider.GetRequiredService<IPaddleBillingClient>();

        first.Should().NotBeSameAs(second);
        first.Products.Should().NotBeSameAs(second.Products);
        provider.GetRequiredService<IPaddleBillingService>()
            .Should().NotBeSameAs(provider.GetRequiredService<IPaddleBillingService>());
    }

    [Fact]
    public async Task Requests_carry_the_auth_version_and_user_agent_headers()
    {
        var stub = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, ListEnvelope);
        var services = new ServiceCollection();
        services
            .AddPaddleBilling(options =>
            {
                options.ApiKey = "pdl_test";
                options.Environment = PaddleBilling.NET.Configurations.PaddleBillingEnvironment.Sandbox;
            })
            .ConfigureHttpClients(builder => builder.ConfigurePrimaryHttpMessageHandler(() => stub));
        using var provider = services.BuildServiceProvider();

        await provider.GetRequiredService<IProductsClient>().ListAsync();

        var request = stub.Requests.Should().ContainSingle().Subject;
        request.RequestUri!.Host.Should().Be("sandbox-api.paddle.com");
        request.Headers.Authorization!.Scheme.Should().Be("Bearer");
        request.Headers.Authorization.Parameter.Should().Be("pdl_test");
        request.Headers.GetValues("Paddle-Version").Should().ContainSingle().Which.Should().Be("1");
        request.Headers.UserAgent.ToString().Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public void ConfigureHttpClients_runs_once_for_the_shared_client()
    {
        var names = new List<string>();
        var services = new ServiceCollection();

        services
            .AddPaddleBilling(options => options.ApiKey = "pdl_test")
            .ConfigureHttpClients(builder => names.Add(builder.Name));

        names.Should().Equal(ServiceCollectionExtensions.HttpClientName);
    }

    [Fact]
    public void Root_client_creates_one_HttpClient_for_all_resources()
    {
        var created = 0;
        var services = new ServiceCollection();
        services
            .AddPaddleBilling(options => options.ApiKey = "pdl_test")
            .ConfigureHttpClients(builder => builder.ConfigureHttpClient(_ => Interlocked.Increment(ref created)));
        using var provider = services.BuildServiceProvider();

        var client = provider.GetRequiredService<IPaddleBillingClient>();
        _ = client.Products;
        _ = client.Customers;
        _ = client.Transactions;

        created.Should().Be(1);
        client.Products.Should().BeSameAs(client.Products);
    }

    [Fact]
    public void Every_resource_client_resolves_and_is_on_the_root_client()
    {
        var resourceInterfaces = typeof(IPaddleBillingClient).Assembly
            .GetExportedTypes()
            .Where(type => type.IsInterface
                && type.Namespace == "PaddleBilling.NET.Interfaces.Clients"
                && type != typeof(IPaddleBillingClient))
            .ToArray();
        var services = new ServiceCollection();
        services.AddPaddleBilling(options => options.ApiKey = "pdl_test");
        using var provider = services.BuildServiceProvider();
        var root = provider.GetRequiredService<IPaddleBillingClient>();

        resourceInterfaces.Should().NotBeEmpty();
        foreach (var type in resourceInterfaces)
        {
            provider.GetService(type).Should().NotBeNull(type.Name);
            typeof(IPaddleBillingClient).GetProperties()
                .Where(property => property.PropertyType == type)
                .Should().ContainSingle(type.Name)
                .Which.GetValue(root).Should().NotBeNull(type.Name);
        }
    }

    [Fact]
    public void A_resource_client_registered_by_the_app_is_kept()
    {
        var fake = Substitute.For<IProductsClient>();
        var services = new ServiceCollection();
        services.AddSingleton(fake);

        services.AddPaddleBilling(options => options.ApiKey = "pdl_test");
        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IProductsClient>().Should().BeSameAs(fake);
    }

    [Fact]
    public void Adding_the_SDK_twice_adds_each_handler_once()
    {
        var services = new ServiceCollection();
        services.AddPaddleBilling(options => options.ApiKey = "pdl_one");
        services.AddPaddleBilling(options => options.ApiKey = "pdl_two");
        using var provider = services.BuildServiceProvider();

        var handler = provider.GetRequiredService<IHttpMessageHandlerFactory>()
            .CreateHandler(ServiceCollectionExtensions.HttpClientName);
        var handlers = new List<HttpMessageHandler>();
        while (handler is DelegatingHandler { InnerHandler: { } inner })
        {
            handlers.Add(handler);
            handler = inner;
        }

        handlers.OfType<PaddleBillingAuthenticationHandler>().Should().ContainSingle();
        handlers.OfType<PaddleBillingUserAgentHandler>().Should().ContainSingle();
    }

    [Fact]
    public void Adding_the_SDK_twice_uses_the_last_options()
    {
        var services = new ServiceCollection();
        services.AddPaddleBilling(options => options.ApiKey = "pdl_one");
        services.AddPaddleBilling(options => options.ApiKey = "pdl_two");
        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IOptions<PaddleBillingOptions>>().Value.ApiKey.Should().Be("pdl_two");
    }

    [Fact]
    public void Services_registered_by_the_app_first_are_kept()
    {
        var verifier = Substitute.For<IWebhookVerifier>();
        var parser = Substitute.For<IWebhookEventParser>();
        var service = Substitute.For<IPaddleBillingService>();
        var client = Substitute.For<IPaddleBillingClient>();
        var services = new ServiceCollection();
        services.AddSingleton(verifier);
        services.AddSingleton(parser);
        services.AddSingleton(service);
        services.AddSingleton(client);

        services.AddPaddleBilling(options => options.ApiKey = "pdl_test");
        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IWebhookVerifier>().Should().BeSameAs(verifier);
        provider.GetRequiredService<IWebhookEventParser>().Should().BeSameAs(parser);
        provider.GetRequiredService<IPaddleBillingService>().Should().BeSameAs(service);
        provider.GetRequiredService<IPaddleBillingClient>().Should().BeSameAs(client);
    }

    private sealed class CountingHandler
    {
        public int Count;
    }

    private sealed class CountingDelegatingHandler : DelegatingHandler
    {
        private readonly CountingHandler _counter;

        public CountingDelegatingHandler(CountingHandler counter) => _counter = counter;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _counter.Count);
            return base.SendAsync(request, cancellationToken);
        }
    }
}
