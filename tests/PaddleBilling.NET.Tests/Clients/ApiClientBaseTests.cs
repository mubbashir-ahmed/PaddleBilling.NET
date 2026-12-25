using System.Net;
using System.Text.Json;
using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Clients;

public class ApiClientBaseTests
{
    [Fact]
    public async Task Get_reads_data_and_request_id()
    {
        var (client, handler) = Create();
        handler.EnqueueJson(HttpStatusCode.OK, """{"data":{"id":"pro_123","name":"Pro"},"meta":{"request_id":"req_123"}}""");

        var result = await client.GetAsync("products/pro_123");

        result.RequestId.Should().Be("req_123");
        result.Data.Should().NotBeNull();
        result.Data!.Id.Should().Be("pro_123");
        result.Data.Name.Should().Be("Pro");
        handler.Requests[0].RequestUri!.AbsolutePath.Should().Be("/products/pro_123");
    }

    [Theory]
    [InlineData("")]
    [InlineData("""{"meta":{"request_id":"req_123"}}""")]
    [InlineData("""{"data":null,"meta":{"request_id":"req_123"}}""")]
    public async Task A_success_response_without_data_throws(string body)
    {
        var (client, handler) = Create();
        handler.EnqueueJson(HttpStatusCode.OK, body);

        var act = () => client.GetAsync("products/pro_123");

        var exception = (await act.Should().ThrowAsync<PaddleBillingApiException>()).Which;
        exception.Message.Should().Contain("no data");
        exception.StatusCode.Should().Be(HttpStatusCode.OK);
        exception.RawResponseBody.Should().Be(body);
    }

    [Fact]
    public async Task List_reads_pagination()
    {
        var (client, handler) = Create();
        handler.EnqueueJson(HttpStatusCode.OK, """
            {"data":[{"id":"pro_1"}],"meta":{"request_id":"req_1","pagination":{"per_page":1,"has_more":true,"estimated_total":4,"next":"https://api.paddle.com/products?after=pro_1"}}}
            """);

        var result = await client.ListAsync("products");

        result.HasMore.Should().BeTrue();
        result.NextCursor.Should().Be("pro_1");
        result.Pagination.Should().NotBeNull();
        result.Pagination!.PerPage.Should().Be(1);
        result.Pagination.EstimatedTotal.Should().Be(4);
        result.Pagination.Next.Should().Contain("after=pro_1");
        result.Data.Should().ContainSingle().Which.Id.Should().Be("pro_1");
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, typeof(PaddleBillingValidationException))]
    [InlineData(HttpStatusCode.Unauthorized, typeof(PaddleBillingAuthenticationException))]
    [InlineData(HttpStatusCode.Forbidden, typeof(PaddleBillingForbiddenException))]
    [InlineData(HttpStatusCode.NotFound, typeof(PaddleBillingNotFoundException))]
    [InlineData(HttpStatusCode.Conflict, typeof(PaddleBillingConflictException))]
    [InlineData((HttpStatusCode)429, typeof(PaddleBillingRateLimitException))]
    public async Task Error_status_throws_the_matching_exception(HttpStatusCode status, Type exceptionType)
    {
        var (client, handler) = Create();
        handler.Enqueue(request =>
        {
            var response = new HttpResponseMessage(status)
            {
                Content = new StringContent("""{"error":{"type":"request_error","code":"invalid_field","detail":"Request does not pass validation.","documentation_url":"https://developer.paddle.com/errors/shared/invalid_field","errors":[{"field":"name","message":"required"}]},"meta":{"request_id":"req_err"}}"""),
            };
            response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
            if (status == (HttpStatusCode)429)
            {
                response.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(TimeSpan.FromSeconds(3));
            }

            return response;
        });

        var act = async () => await client.GetAsync("products/missing");

        var error = (await act.Should().ThrowAsync<PaddleBillingApiException>()).Which;
        error.Should().BeOfType(exceptionType);
        error.RequestId.Should().Be("req_err");
        error.ErrorCode.Should().Be("invalid_field");
        error.DocumentationUrl.Should().Contain("invalid_field");
        error.Message.Should().Be("Request does not pass validation.");
        error.Error.Type.Should().Be("request_error");
        error.Error.Code.Should().Be("invalid_field");
        error.Error.Detail.Should().Be("Request does not pass validation.");
        error.Error.RequestId.Should().Be("req_err");
        error.Error.RawResponseBody.Should().Contain("\"invalid_field\"");
        error.Error.Errors.Should().ContainSingle().Which.Message.Should().Be("required");
        if (error is PaddleBillingValidationException validation)
        {
            validation.Errors.Should().ContainSingle().Which.Field.Should().Be("name");
        }

        if (error is PaddleBillingRateLimitException rateLimit)
        {
            rateLimit.RetryAfter.Should().Be(TimeSpan.FromSeconds(3));
        }
    }

    [Fact]
    public async Task Other_error_status_throws_the_base_exception_with_the_header_request_id()
    {
        var (client, handler) = Create();
        handler.Enqueue(_ =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("""{"error":{"type":"api_error","code":"internal_error","detail":"Something went wrong."},"meta":{"request_id":"req_meta"}}"""),
            };
            response.Headers.Add("Request-Id", "req_header");
            return response;
        });

        var act = () => client.GetAsync("products/pro_123");

        var error = (await act.Should().ThrowAsync<PaddleBillingApiException>()).Which;
        error.Should().BeOfType<PaddleBillingApiException>();
        error.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        error.Error.Type.Should().Be("api_error");
        error.Error.Detail.Should().Be("Something went wrong.");
        error.Error.RequestId.Should().Be("req_header");
        error.Error.Errors.Should().BeEmpty();
    }

    [Fact]
    public async Task An_error_body_that_is_not_json_still_keeps_the_raw_body()
    {
        var (client, handler) = Create();
        handler.EnqueueJson(HttpStatusCode.BadGateway, "<html>Bad gateway</html>");

        var act = () => client.GetAsync("products/pro_123");

        var error = (await act.Should().ThrowAsync<PaddleBillingApiException>()).Which;
        error.Message.Should().Be("The Paddle Billing API returned an error response.");
        error.Error.RawResponseBody.Should().Be("<html>Bad gateway</html>");
        error.Error.Type.Should().BeNull();
        error.Error.Errors.Should().BeEmpty();
    }

    [Fact]
    public async Task The_header_request_id_wins_over_meta()
    {
        var (client, handler) = Create();
        handler.Enqueue(_ =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"data":{"id":"pro_123"},"meta":{"request_id":"req_meta"}}"""),
            };
            response.Headers.Add("Request-Id", "req_header");
            return response;
        });

        var result = await client.GetAsync("products/pro_123");

        result.RequestId.Should().Be("req_header");
    }

    [Fact]
    public async Task A_whitespace_success_body_throws_no_data()
    {
        var (client, handler) = Create();
        handler.EnqueueJson(HttpStatusCode.OK, "  \n ");

        var act = () => client.GetAsync("products/pro_123");

        var exception = (await act.Should().ThrowAsync<PaddleBillingApiException>()).Which;
        exception.Message.Should().Contain("no data");
        exception.InnerException.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("""{"meta":{"request_id":"req_1"}}""")]
    [InlineData("""{"data":null}""")]
    public async Task A_list_without_data_is_empty(string body)
    {
        var (client, handler) = Create();
        handler.EnqueueJson(HttpStatusCode.OK, body);

        var result = await client.ListAsync("products");

        result.Data.Should().BeEmpty();
        result.Pagination.Should().BeNull();
    }

    [Theory]
    [InlineData("""{"data":{"id":"pro_1"}}""")]
    [InlineData("""{"data":[],"meta":"oops"}""")]
    [InlineData("[]")]
    public async Task A_list_body_with_the_wrong_shape_throws_unreadable(string body)
    {
        var (client, handler) = Create();
        handler.EnqueueJson(HttpStatusCode.OK, body);

        var act = () => client.ListAsync("products");

        var exception = (await act.Should().ThrowAsync<PaddleBillingApiException>()).Which;
        exception.Message.Should().Contain("could not be read");
        exception.RawResponseBody.Should().Be(body);
        exception.InnerException.Should().BeOfType<JsonException>();
    }

    private static (ProbeClient Client, StubHttpMessageHandler Handler) Create()
    {
        var handler = new StubHttpMessageHandler();
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") };
        return (new ProbeClient(httpClient), handler);
    }

    private sealed class ProbeModel
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
    }

    private sealed class ProbeClient : ApiClientBase
    {
        public ProbeClient(HttpClient httpClient)
            : base(httpClient)
        {
        }

        public Task<PaddleBillingResponse<ProbeModel>> GetAsync(string path, CancellationToken cancellationToken = default)
            => GetAsync<ProbeModel>(path, null, cancellationToken);

        public Task<PaddleBillingListResponse<ProbeModel>> ListAsync(string path, CancellationToken cancellationToken = default)
            => GetListAsync<ProbeModel>(path, null, cancellationToken);
    }
}
