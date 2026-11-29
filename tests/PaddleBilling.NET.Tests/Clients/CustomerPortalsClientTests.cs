using System.Net;
using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Requests;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Clients;

public class CustomerPortalsClientTests
{
    [Fact]
    public async Task CreateSessionAsync_sends_the_documented_request()
    {
        var handler = new StubHttpMessageHandler();
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.paddle.com/"),
        };
        var client = new CustomerPortalsClient(httpClient);
        handler.EnqueueJson(HttpStatusCode.OK,
            """{"data":{"id":"id_test"},"meta":{"request_id":"req_test"}}""");

        var result = await client.CreateSessionAsync("id_test", new CustomerPortalSessionCreate());

        var request = handler.Requests.Should().ContainSingle().Subject;
        request.Method.Method.Should().Be("POST");
        request.RequestUri!.AbsolutePath.Should().Be("/customers/id_test/portal-sessions");
        request.RequestUri!.Query.Should().BeEmpty();
        result.RequestId.Should().Be("req_test");
        result.Data.Should().NotBeNull();
    }
}
