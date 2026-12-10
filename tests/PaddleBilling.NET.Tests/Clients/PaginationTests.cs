using System.Net;
using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Clients;

public class PaginationTests
{
    private const string FirstPage = """{"data":[{"id":"pro_1"},{"id":"pro_2"}],"meta":{"request_id":"req_1","pagination":{"per_page":2,"next":"https://api.paddle.com/products?after=pro_2&per_page=2&status=active","has_more":true,"estimated_total":3}}}""";
    private const string LastPage = """{"data":[{"id":"pro_3"}],"meta":{"request_id":"req_2","pagination":{"per_page":2,"next":"https://api.paddle.com/products?after=pro_3&per_page=2&status=active","has_more":false,"estimated_total":3}}}""";

    [Fact]
    public void NextCursor_reads_after_from_the_next_url()
    {
        Page("https://api.paddle.com/products?per_page=2&after=pro_01h%2Bx").NextCursor.Should().Be("pro_01h+x");
        Page("https://api.paddle.com/products?per_page=2").NextCursor.Should().BeNull();
        Page(null).NextCursor.Should().BeNull();
    }

    [Fact]
    public async Task ListAllAsync_follows_the_cursor_until_has_more_is_false()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, FirstPage).EnqueueJson(HttpStatusCode.OK, LastPage);
        IProductsClient client = new ProductsClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });
        var query = new ListProductsQuery { PerPage = 2, Status = new[] { Status.Active } };

        var ids = new List<string?>();
        await foreach (var product in client.ListAllAsync(query))
        {
            ids.Add(product.Id);
        }

        ids.Should().Equal("pro_1", "pro_2", "pro_3");
        handler.Requests.Should().HaveCount(2);
        handler.Requests[0].RequestUri!.Query.Should().NotContain("after=");
        handler.Requests[1].RequestUri!.Query.Should().Contain("after=pro_2").And.Contain("per_page=2").And.Contain("status=active");
        query.After.Should().BeNull("the caller's query is copied, not modified");
    }

    [Fact]
    public async Task ListAllAsync_stops_requesting_when_enumeration_stops()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, FirstPage).EnqueueJson(HttpStatusCode.OK, LastPage);
        IProductsClient client = new ProductsClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

        await foreach (var product in client.ListAllAsync())
        {
            break;
        }

        handler.Requests.Should().HaveCount(1);
    }

    [Fact]
    public async Task ListAllAsync_passes_parent_ids_for_nested_lists()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, """{"data":[{"id":"add_1"}],"meta":{"pagination":{"has_more":false}}}""");
        IAddressesClient client = new AddressesClient(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

        var addresses = new List<Address>();
        await foreach (var address in client.ListAllAsync("ctm_1"))
        {
            addresses.Add(address);
        }

        addresses.Should().ContainSingle();
        handler.Requests.Single().RequestUri!.AbsolutePath.Should().Be("/customers/ctm_1/addresses");
    }

    private static PaddleBillingListResponse<object> Page(string? next)
        => new(Array.Empty<object>(), null, new PaddleBillingPageInfo(null, next, true, null));
}
