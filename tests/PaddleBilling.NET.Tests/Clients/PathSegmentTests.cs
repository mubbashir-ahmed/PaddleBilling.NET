using System.Net;
using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Clients;

public class PathSegmentTests
{
    private static HttpClient Http(StubHttpMessageHandler handler)
        => new(handler) { BaseAddress = new Uri("https://api.paddle.com/") };

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(".")]
    [InlineData("..")]
    public async Task Ids_that_would_change_the_path_are_rejected_before_sending(string id)
    {
        var handler = new StubHttpMessageHandler();
        var client = new CustomersClient(Http(handler));

        var act = () => client.GetAsync(id);

        (await act.Should().ThrowAsync<ArgumentException>()).Which.ParamName.Should().Be("customerId");
        handler.Requests.Should().BeEmpty();
    }

    [Fact]
    public async Task Ids_with_reserved_characters_are_escaped_into_one_segment()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, """{"data":{"id":"ctm_1"}}""");
        var client = new CustomersClient(Http(handler));

        await client.GetAsync("a/b?c");

        handler.Requests.Single().RequestUri!.AbsoluteUri.Should().Be("https://api.paddle.com/customers/a%2Fb%3Fc");
    }
}
