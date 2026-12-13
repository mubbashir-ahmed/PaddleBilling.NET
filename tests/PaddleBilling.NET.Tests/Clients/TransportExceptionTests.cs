using System.Net;
using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Clients;

public class TransportExceptionTests
{
    private static readonly Uri BaseAddress = new("https://api.paddle.test/");

    [Fact]
    public async Task A_connection_failure_throws_a_transport_exception()
    {
        var failure = new HttpRequestException("No such host is known.");
        var client = new CustomersClient(Http(new StubHttpMessageHandler().Enqueue(_ => throw failure)));

        var act = () => client.GetAsync("ctm_1");

        var thrown = (await act.Should().ThrowAsync<PaddleBillingTransportException>()).Which;
        thrown.Should().NotBeOfType<PaddleBillingTimeoutException>();
        thrown.InnerException.Should().BeSameAs(failure);
        thrown.Method.Should().Be(HttpMethod.Get);
        thrown.RequestPath.Should().Be("/customers/ctm_1");
        thrown.Message.Should().Contain("No such host is known.");
    }

    [Fact]
    public async Task A_dropped_connection_throws_a_transport_exception()
    {
        var client = new CustomersClient(Http(new StubHttpMessageHandler().Enqueue(_ => throw new IOException("Connection reset."))));

        var act = () => client.ListAsync();

        (await act.Should().ThrowAsync<PaddleBillingTransportException>()).Which.InnerException.Should().BeOfType<IOException>();
    }

    [Fact]
    public async Task A_no_content_delete_wraps_transport_failures_too()
    {
        var client = new NotificationSettingsClient(Http(new StubHttpMessageHandler().Enqueue(_ => throw new HttpRequestException("refused"))));

        var act = () => client.DeleteAsync("ntfset_1");

        (await act.Should().ThrowAsync<PaddleBillingTransportException>()).Which.Method.Should().Be(HttpMethod.Delete);
    }

    [Fact]
    public async Task The_query_string_is_left_out_of_the_path()
    {
        var client = new CustomersClient(Http(new StubHttpMessageHandler().Enqueue(_ => throw new HttpRequestException("refused"))));

        var act = () => client.ListAsync(new() { Email = ["someone@example.com"] });

        var thrown = (await act.Should().ThrowAsync<PaddleBillingTransportException>()).Which;
        thrown.RequestPath.Should().Be("/customers");
        thrown.Message.Should().NotContain("example.com");
    }

    [Fact]
    public async Task The_HttpClient_timeout_throws_a_timeout_exception()
    {
        var http = new HttpClient(new HangingHandler()) { BaseAddress = BaseAddress, Timeout = TimeSpan.FromMilliseconds(100) };
        var client = new CustomersClient(http);

        var act = () => client.GetAsync("ctm_1");

        var thrown = (await act.Should().ThrowAsync<PaddleBillingTimeoutException>()).Which;
        thrown.Should().BeAssignableTo<PaddleBillingTransportException>();
        thrown.InnerException.Should().BeAssignableTo<OperationCanceledException>();
        thrown.Message.Should().Contain("timed out");
    }

    [Fact]
    public async Task The_callers_own_cancellation_is_not_wrapped()
    {
        var client = new CustomersClient(Http(new HangingHandler()));
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

        var act = () => client.GetAsync("ctm_1", cancellation.Token);

        (await act.Should().ThrowAsync<OperationCanceledException>()).Which.Should().NotBeAssignableTo<PaddleBillingException>();
    }

    [Fact]
    public async Task Paddle_error_responses_are_not_wrapped()
    {
        var client = new CustomersClient(Http(new StubHttpMessageHandler().Enqueue(HttpStatusCode.NotFound, "{}")));

        var act = () => client.GetAsync("ctm_1");

        await act.Should().ThrowAsync<PaddleBillingNotFoundException>();
    }

    private static HttpClient Http(HttpMessageHandler handler) => new(handler) { BaseAddress = BaseAddress };

    private sealed class HangingHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            throw new InvalidOperationException("Unreachable.");
        }
    }
}
