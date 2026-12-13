using System.Net;
using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Requests;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Clients;

public class RequestSafetyTests
{
    private static HttpClient Http(StubHttpMessageHandler handler)
        => new(handler) { BaseAddress = new Uri("https://api.paddle.com/") };

    [Fact]
    public async Task An_unreadable_success_body_throws_a_PaddleBillingApiException()
    {
        var handler = new StubHttpMessageHandler().Enqueue(HttpStatusCode.OK, "<html>proxy login</html>", "text/html");
        var client = new CustomersClient(Http(handler));

        var act = () => client.GetAsync("ctm_1");

        var thrown = (await act.Should().ThrowAsync<PaddleBillingApiException>()).Which;
        thrown.StatusCode.Should().Be(HttpStatusCode.OK);
        thrown.RawResponseBody.Should().Be("<html>proxy login</html>");
        thrown.InnerException.Should().BeAssignableTo<System.Text.Json.JsonException>();
    }

    [Fact]
    public async Task An_unreadable_list_body_throws_a_PaddleBillingApiException()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, """{"data":[{"id":5""");
        var client = new CustomersClient(Http(handler));

        var act = () => client.ListAsync();

        await act.Should().ThrowAsync<PaddleBillingApiException>();
    }

    [Fact]
    public async Task A_body_with_an_Unrecognized_enum_fails_before_sending()
    {
        var handler = new StubHttpMessageHandler();
        var client = new TransactionsClient(Http(handler));

        var act = () => client.CreateAsync(new TransactionCreate { CollectionMode = CollectionMode.Unrecognized, Items = [] });

        (await act.Should().ThrowAsync<ArgumentException>()).Which.InnerException.Should().BeAssignableTo<System.Text.Json.JsonException>();
        handler.Requests.Should().BeEmpty();
    }

    [Fact]
    public async Task Request_bodies_are_sent_as_utf8_json()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.Created, """{"data":{"id":"txn_1"}}""");
        var client = new TransactionsClient(Http(handler));

        await client.CreateAsync(new TransactionCreate { CollectionMode = CollectionMode.Manual, Items = [] });

        var content = handler.Requests.Single().Content!;
        content.Headers.ContentType!.MediaType.Should().Be("application/json");
        content.Headers.ContentType.CharSet.Should().Be("utf-8");
        handler.RequestBodies.Single().Should().Contain("\"collection_mode\":\"manual\"");
    }

    [Fact]
    public async Task Explore_metrics_query_exposes_its_pagination()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK,
            """{"data":{},"meta":{"request_id":"req_1","pagination":{"per_page":2,"next":"https://api.paddle.com/metrics/explore?after=eyJ2IjoxfQ%3D%3D","has_more":true,"estimated_total":5}}}""");
        var client = new MetricsClient(Http(handler));

        var result = await client.RunExploreMetricsQueryAsync(new MetricsExploreRequest { Entity = MetricEntity.TransactionsCompleted, From = "2026-01-01", To = "2026-02-01", Measures = [] });

        result.Pagination.Should().NotBeNull();
        result.Pagination!.HasMore.Should().BeTrue();
        result.Pagination.PerPage.Should().Be(2);
        result.Pagination.EstimatedTotal.Should().Be(5);
        result.Pagination.NextCursor.Should().Be("eyJ2IjoxfQ==");
    }

    [Fact]
    public async Task Single_resource_responses_have_no_pagination()
    {
        var handler = new StubHttpMessageHandler().EnqueueJson(HttpStatusCode.OK, """{"data":{"id":"ctm_1"},"meta":{"request_id":"req_1"}}""");
        var client = new CustomersClient(Http(handler));

        var result = await client.GetAsync("ctm_1");

        result.Pagination.Should().BeNull();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(86401)]
    public async Task Rotation_grace_period_outside_the_documented_range_is_rejected(int seconds)
    {
        var handler = new StubHttpMessageHandler();
        var client = new ApiKeysClient(Http(handler));

        var act = () => client.CreateRotationAsync("apikey_1", new ApiKeyRotationCreate { GracePeriodSeconds = seconds });

        await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
        handler.Requests.Should().BeEmpty();
    }

    [Fact]
    public void Date_time_filters_keep_microseconds_and_operators()
    {
        var at = new DateTimeOffset(2024, 4, 12, 10, 18, 33, TimeSpan.Zero).AddTicks(5791420);
        var query = new ListTransactionsQuery
        {
            UpdatedAt = new DateTimeFilter { After = at, BeforeOrEqual = at.AddHours(1) },
            CreatedAt = new DateTimeFilter { EqualTo = new DateTimeOffset(2024, 1, 2, 3, 4, 5, TimeSpan.FromHours(2)) },
        };

        var text = query.ToQueryString();

        text.Should().Contain("updated_at[GT]=2024-04-12T10%3A18%3A33.579142Z");
        text.Should().Contain("updated_at[LTE]=2024-04-12T11%3A18%3A33.579142Z");
        text.Should().Contain("created_at=2024-01-02T01%3A04%3A05Z");
    }

    [Fact]
    public void List_values_are_escaped_but_their_separators_are_not()
    {
        var query = new ListTransactionsQuery
        {
            InvoiceNumber = new[] { "INV,1", "a&b" },
            Status = new[] { TransactionStatus.Billed, TransactionStatus.Paid },
        };

        var text = query.ToQueryString();

        text.Should().Contain("invoice_number=INV%2C1,a%26b");
        text.Should().Contain("status=billed,paid");
    }
}
