using System.Net;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Extensions;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;

namespace PaddleBilling.NET.Tests.Extensions;

public class ResilienceRetryTests
{
    private const string TransactionEnvelope = """{"data":{"id":"txn_1"},"meta":{"request_id":"req_1"}}""";
    private const string ListEnvelope = """{"data":[],"meta":{"request_id":"req_1","pagination":{"per_page":1,"has_more":false}}}""";

    [Fact]
    public async Task Post_is_not_retried_after_a_server_error()
    {
        var handler = new StubHttpMessageHandler()
            .Enqueue(HttpStatusCode.ServiceUnavailable, "{}")
            .EnqueueJson(HttpStatusCode.Created, TransactionEnvelope);
        var client = CreateTransactionsClient(handler);

        var act = () => client.CreateAsync(new TransactionCreate { Items = [] });

        await act.Should().ThrowAsync<PaddleBillingApiException>();
        handler.Requests.Should().HaveCount(1);
    }

    [Fact]
    public async Task Post_is_retried_when_rate_limited()
    {
        var handler = new StubHttpMessageHandler()
            .Enqueue((HttpStatusCode)429, "{}")
            .EnqueueJson(HttpStatusCode.Created, TransactionEnvelope);
        var client = CreateTransactionsClient(handler);

        var result = await client.CreateAsync(new TransactionCreate { Items = [] });

        result.Data!.Id.Should().Be("txn_1");
        handler.Requests.Should().HaveCount(2);
    }

    [Fact]
    public async Task Get_is_retried_after_a_server_error()
    {
        var handler = new StubHttpMessageHandler()
            .Enqueue(HttpStatusCode.ServiceUnavailable, "{}")
            .EnqueueJson(HttpStatusCode.OK, ListEnvelope);
        var client = CreateTransactionsClient(handler);

        await client.ListAsync();

        handler.Requests.Should().HaveCount(2);
    }

    [Fact]
    public async Task Preview_post_is_retried_after_a_server_error()
    {
        var handler = new StubHttpMessageHandler()
            .Enqueue(HttpStatusCode.ServiceUnavailable, "{}")
            .EnqueueJson(HttpStatusCode.OK, TransactionEnvelope);
        var client = CreateTransactionsClient(handler);

        await client.PreviewCreateAsync(new TransactionPreviewCreatePaddleIds { CustomerId = "ctm_1", AddressId = "add_1", Items = [] });

        handler.Requests.Should().HaveCount(2);
    }

    [Fact]
    public async Task Pricing_preview_post_is_retried_after_a_server_error()
    {
        var handler = new StubHttpMessageHandler()
            .Enqueue(HttpStatusCode.ServiceUnavailable, "{}")
            .EnqueueJson(HttpStatusCode.OK, """{"data":{},"meta":{"request_id":"req_1"}}""");
        var client = CreateClient<IPricingPreviewClient>(handler);

        await client.PreviewPricesAsync(new TransactionPricingPreviewRequest { Items = [] });

        handler.Requests.Should().HaveCount(2);
    }

    [Fact]
    public async Task Metrics_explore_post_is_retried_after_a_server_error()
    {
        var handler = new StubHttpMessageHandler()
            .Enqueue(HttpStatusCode.ServiceUnavailable, "{}")
            .EnqueueJson(HttpStatusCode.OK, """{"data":{},"meta":{"request_id":"req_1"}}""");
        var client = CreateClient<IMetricsClient>(handler);

        await client.RunExploreMetricsQueryAsync(new MetricsExploreRequest
        {
            Entity = MetricEntity.TransactionsCompleted,
            From = "2026-01-01",
            To = "2026-02-01",
            Measures = [],
        });

        handler.Requests.Should().HaveCount(2);
        handler.Requests[0].RequestUri!.AbsolutePath.Should().Be("/metrics/explore");
    }

    [Fact]
    public void Adding_resilience_twice_throws()
    {
        var services = new ServiceCollection();
        var builder = services.AddPaddleBilling(options => options.ApiKey = "pdl_test").AddPaddleBillingResilience();

        var act = () => builder.AddPaddleBillingResilience();

        act.Should().Throw<InvalidOperationException>();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Resilience_turns_off_the_HttpClient_timeout_in_either_order(bool resilienceFirst)
    {
        var services = new ServiceCollection();
        if (resilienceFirst)
        {
            services.AddPaddleBillingResilience();
        }

        services.AddPaddleBilling(options => options.ApiKey = "pdl_test");
        if (!resilienceFirst)
        {
            services.AddPaddleBillingResilience();
        }

        using var provider = services.BuildServiceProvider();

        using var client = provider.GetRequiredService<IHttpClientFactory>()
            .CreateClient(ServiceCollectionExtensions.HttpClientName);

        client.Timeout.Should().Be(Timeout.InfiniteTimeSpan);
    }

    private static ITransactionsClient CreateTransactionsClient(StubHttpMessageHandler handler)
        => CreateClient<ITransactionsClient>(handler);

    private static TClient CreateClient<TClient>(StubHttpMessageHandler handler)
        where TClient : notnull
    {
        var services = new ServiceCollection();
        services
            .AddPaddleBilling(options =>
            {
                options.ApiKey = "pdl_test";
                options.BaseAddress = new Uri("https://api.paddle.test/");
            })
            .AddPaddleBillingResilience(options =>
            {
                options.Retry.Delay = TimeSpan.Zero;
                options.Retry.UseJitter = false;
                options.Retry.MaxRetryAttempts = 2;
            });
        services.AddHttpClient(ServiceCollectionExtensions.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);

        return services.BuildServiceProvider().GetRequiredService<TClient>();
    }
}
