using System.Net;
using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Requests;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Clients;

public class AccountClientTests
{
    [Fact]
    public async Task GetAsync_sends_the_documented_request()
    {
        var handler = new StubHttpMessageHandler();
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.paddle.com/"),
        };
        var client = new AccountClient(httpClient);
        handler.EnqueueJson(HttpStatusCode.OK,
            """{"data":{"id":"id_test"},"meta":{"request_id":"req_test"}}""");

        var result = await client.GetAsync();

        var request = handler.Requests.Should().ContainSingle().Subject;
        request.Method.Method.Should().Be("GET");
        request.RequestUri!.AbsolutePath.Should().Be("/account");
        request.RequestUri!.Query.Should().BeEmpty();
        result.RequestId.Should().Be("req_test");
        result.Data.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateAsync_sends_the_documented_request()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, """{"data":{"id":"acc_1"},"meta":{"request_id":"req_test"}}""");
        var client = new AccountClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

        await client.UpdateAsync(new AccountDetailsUpdate { Email = "billing@example.com" });

        var request = handler.Requests.Should().ContainSingle().Subject;
        request.Method.Method.Should().Be("PATCH");
        request.RequestUri!.AbsolutePath.Should().Be("/account");
        handler.RequestBodies.Single().Should().Be("""{"email":"billing@example.com"}""");
    }

    [Fact]
    public async Task Obsolete_PatchAsync_sends_the_same_request_as_UpdateAsync()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, """{"data":{"id":"acc_1"},"meta":{"request_id":"req_test"}}""");
        var client = new AccountClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

#pragma warning disable CS0618 // the old name must keep working until it is removed
        await client.PatchAsync(new AccountDetailsUpdate { Email = "billing@example.com" });
#pragma warning restore CS0618

        var request = handler.Requests.Should().ContainSingle().Subject;
        request.Method.Method.Should().Be("PATCH");
        request.RequestUri!.AbsolutePath.Should().Be("/account");
        handler.RequestBodies.Single().Should().Be("""{"email":"billing@example.com"}""");
    }
}
