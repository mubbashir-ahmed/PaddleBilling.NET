using System.Net;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Extensions;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Tests.TestHelpers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace PaddleBilling.NET.Tests.Extensions;

public class ResilienceExceptionTests
{
    [Fact]
    public async Task A_pipeline_timeout_throws_a_timeout_exception_instead_of_pollys()
    {
        var client = CreateTransactionsClient(new HangingHandler(), options =>
        {
            options.AttemptTimeout.Timeout = TimeSpan.FromMilliseconds(100);
            options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(5);
        });

        var act = () => client.CreateAsync(new TransactionCreate { Items = [] });

        var thrown = (await act.Should().ThrowAsync<PaddleBillingTimeoutException>()).Which;
        thrown.InnerException.Should().BeOfType<TimeoutRejectedException>();
        thrown.Method.Should().Be(HttpMethod.Post);
        thrown.RequestPath.Should().Be("/transactions");
    }

    [Fact]
    public async Task An_open_circuit_throws_a_transport_exception_instead_of_pollys()
    {
        var handler = new StubHttpMessageHandler();
        for (var i = 0; i < 5; i++)
        {
            handler.Enqueue(HttpStatusCode.InternalServerError, "{}");
        }

        var client = CreateTransactionsClient(handler, options =>
        {
            options.CircuitBreaker.MinimumThroughput = 2;
            options.CircuitBreaker.FailureRatio = 0.5;
        });

        // Two failed attempts open the circuit, so the third attempt is rejected without being sent.
        var act = () => client.GetAsync("txn_1");

        var thrown = (await act.Should().ThrowAsync<PaddleBillingTransportException>()).Which;
        thrown.Should().NotBeOfType<PaddleBillingTimeoutException>();
        thrown.InnerException.Should().BeAssignableTo<BrokenCircuitException>();
        thrown.RequestPath.Should().Be("/transactions/txn_1");
        handler.Requests.Should().HaveCount(2);
    }

    private static ITransactionsClient CreateTransactionsClient(HttpMessageHandler handler, Action<HttpStandardResilienceOptions> configure)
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
                configure(options);
            });
        services.AddHttpClient(ServiceCollectionExtensions.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => handler);

        return services.BuildServiceProvider().GetRequiredService<ITransactionsClient>();
    }

    private sealed class HangingHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            throw new InvalidOperationException("Unreachable.");
        }
    }
}
