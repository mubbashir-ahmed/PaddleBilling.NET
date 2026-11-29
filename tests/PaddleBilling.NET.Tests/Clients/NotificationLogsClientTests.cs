using System.Net;
using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Models.Requests;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Clients;

public class NotificationLogsClientTests
{
    [Fact]
    public async Task ListAsync_sends_the_documented_request()
    {
        var handler = new StubHttpMessageHandler();
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.paddle.com/"),
        };
        var client = new NotificationLogsClient(httpClient);
        handler.EnqueueJson(HttpStatusCode.OK,
            """{"data":[{"id":"id_test"}],"meta":{"request_id":"req_test","pagination":{"per_page":1,"has_more":false,"estimated_total":1,"next":"https://api.paddle.com/next"}}}""");

        var result = await client.ListAsync("id_test", new ListNotificationLogsQuery { PerPage = 2 });

        var request = handler.Requests.Should().ContainSingle().Subject;
        request.Method.Method.Should().Be("GET");
        request.RequestUri!.AbsolutePath.Should().Be("/notifications/id_test/logs");
        request.RequestUri!.Query.Should().Contain("per_page=2");
        result.RequestId.Should().Be("req_test");
        result.Data.Should().NotBeEmpty();
        result.HasMore.Should().BeFalse();
    }
}
