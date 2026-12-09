using System.Net;
using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Requests;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Clients;

public class ListQueryTests
{
    private static readonly string[] ProductIds = { "pro_2", "pro_3" };

    private const string EmptyPage =
        """{"data":[],"meta":{"request_id":"req_test","pagination":{"per_page":0,"has_more":false,"estimated_total":-1}}}""";

    [Fact]
    public async Task Paging_parameters_and_filters_are_both_written()
    {
        var (client, handler) = Create();

        await client.ListAsync(new ListProductsQuery
        {
            After = "pro_1",
            PerPage = 25,
            OrderBy = "id[DESC]",
            Id = ProductIds,
        });

        var query = handler.Requests.Single().RequestUri!.Query;
        query.Should().Contain("after=pro_1");
        query.Should().Contain("per_page=25");
        query.Should().Contain("order_by=id%5BDESC%5D"); // values are escaped; only key brackets stay literal
        query.Should().Contain("id=pro_2,pro_3");
    }

    [Fact]
    public async Task SkipCount_true_sends_the_header()
    {
        var (client, handler) = Create();

        await client.ListAsync(new ListProductsQuery { SkipCount = true });

        var request = handler.Requests.Single();
        request.Headers.TryGetValues("Skip-Count", out var values).Should().BeTrue();
        values.Should().ContainSingle().Which.Should().Be("true");
        request.RequestUri!.Query.Should().NotContain("skip");
    }

    [Theory]
    [InlineData(null)]
    [InlineData(false)]
    public async Task SkipCount_unset_or_false_sends_no_header(bool? skipCount)
    {
        var (client, handler) = Create();

        await client.ListAsync(new ListProductsQuery { SkipCount = skipCount });

        handler.Requests.Single().Headers.Contains("Skip-Count").Should().BeFalse();
    }

    [Fact]
    public void List_queries_share_the_base_class()
    {
        new ListProductsQuery().Should().BeAssignableTo<PaddleBillingListQuery>();
        new ListProductsQuery().Should().BeAssignableTo<ICursorQuery>();
    }

    private static (ProductsClient Client, StubHttpMessageHandler Handler) Create()
    {
        var handler = new StubHttpMessageHandler();
        handler.EnqueueJson(HttpStatusCode.OK, EmptyPage);
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") };
        return (new ProductsClient(httpClient), handler);
    }
}
