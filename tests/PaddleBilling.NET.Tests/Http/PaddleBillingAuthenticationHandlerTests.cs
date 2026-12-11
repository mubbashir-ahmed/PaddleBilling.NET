using System.Net;
using System.Net.Http.Headers;
using PaddleBilling.NET.Configurations;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Tests.TestHelpers;
using Microsoft.Extensions.Options;

namespace PaddleBilling.NET.Tests.Http;

public class PaddleBillingAuthenticationHandlerTests
{
    [Theory]
    [InlineData("https://api.paddle.com/products")]
    [InlineData("https://API.PADDLE.COM/products")]
    [InlineData("https://api.paddle.com:443/products")]
    public async Task Request_to_the_configured_address_gets_the_key(string url)
    {
        var sent = await SendAsync(new PaddleBillingOptions { ApiKey = "pdl_test" }, url);

        sent.Headers.Authorization.Should().Be(new AuthenticationHeaderValue("Bearer", "pdl_test"));
        sent.Headers.Contains("Paddle-Version").Should().BeTrue();
    }

    [Theory]
    [InlineData("https://storage.example.test/report.csv")]
    [InlineData("https://api.paddle.com.example.test/products")]
    [InlineData("https://sandbox-api.paddle.com/products")]
    [InlineData("http://api.paddle.com/products")]
    [InlineData("https://api.paddle.com:8443/products")]
    public async Task Request_to_another_address_gets_no_Paddle_headers(string url)
    {
        var sent = await SendAsync(new PaddleBillingOptions { ApiKey = "pdl_test" }, url);

        sent.Headers.Authorization.Should().BeNull();
        sent.Headers.Contains("Paddle-Version").Should().BeFalse();
        sent.Headers.Accept.Should().BeEmpty();
    }

    [Fact]
    public async Task Sandbox_request_gets_the_key_when_sandbox_is_configured()
    {
        var options = new PaddleBillingOptions { ApiKey = "pdl_test", Environment = PaddleBillingEnvironment.Sandbox };

        var sent = await SendAsync(options, "https://sandbox-api.paddle.com/products");

        sent.Headers.Authorization!.Parameter.Should().Be("pdl_test");
    }

    [Theory]
    [InlineData("http://localhost:5000/paddle/products", true)]
    [InlineData("https://api.paddle.com/products", false)]
    public async Task A_custom_BaseAddress_replaces_the_default_address(string url, bool expectKey)
    {
        var options = new PaddleBillingOptions { ApiKey = "pdl_test", BaseAddress = new Uri("http://localhost:5000/paddle") };

        var sent = await SendAsync(options, url);

        (sent.Headers.Authorization is not null).Should().Be(expectKey);
    }

    [Fact]
    public async Task An_Authorization_header_set_by_the_caller_is_kept()
    {
        var sent = await SendAsync(
            new PaddleBillingOptions { ApiKey = "pdl_test" },
            "https://api.paddle.com/products",
            new AuthenticationHeaderValue("Bearer", "caller"));

        sent.Headers.Authorization!.Parameter.Should().Be("caller");
    }

    private static async Task<HttpRequestMessage> SendAsync(
        PaddleBillingOptions options,
        string url,
        AuthenticationHeaderValue? authorization = null)
    {
        var monitor = Substitute.For<IOptionsMonitor<PaddleBillingOptions>>();
        monitor.CurrentValue.Returns(options);
        var stub = new StubHttpMessageHandler().Enqueue(HttpStatusCode.OK, "{}");
        using var invoker = new HttpMessageInvoker(new PaddleBillingAuthenticationHandler(monitor) { InnerHandler = stub });
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = authorization;

        await invoker.SendAsync(request, CancellationToken.None);

        return stub.Requests.Should().ContainSingle().Subject;
    }
}
