using System.Net;
using System.Net.Http.Headers;
using System.Text;
using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Tests.TestHelpers;

namespace PaddleBilling.NET.Tests.Clients;

public class ErrorMappingTests
{
    private const string ErrorBody = """{"error":{"type":"request_error","code":"some_code","detail":"Something went wrong.","documentation_url":"https://developer.paddle.com/errors/shared/some_code"},"meta":{"request_id":"req_body"}}""";

    [Theory]
    [InlineData(400, typeof(PaddleBillingValidationException))]
    [InlineData(401, typeof(PaddleBillingAuthenticationException))]
    [InlineData(403, typeof(PaddleBillingForbiddenException))]
    [InlineData(404, typeof(PaddleBillingNotFoundException))]
    [InlineData(409, typeof(PaddleBillingConflictException))]
    [InlineData(429, typeof(PaddleBillingRateLimitException))]
    [InlineData(500, typeof(PaddleBillingApiException))]
    [InlineData(503, typeof(PaddleBillingApiException))]
    public async Task Status_codes_map_to_typed_exceptions_with_error_details(int status, Type expected)
    {
        var client = Client(new StubHttpMessageHandler().Enqueue((HttpStatusCode)status, ErrorBody));

        var act = () => client.GetAsync("ctm_1");

        var thrown = (await act.Should().ThrowAsync<PaddleBillingApiException>()).Which;
        thrown.Should().BeOfType(expected);
        thrown.StatusCode.Should().Be((HttpStatusCode)status);
        thrown.Message.Should().Be("Something went wrong.");
        thrown.ErrorType.Should().Be("request_error");
        thrown.ErrorCode.Should().Be("some_code");
        thrown.DocumentationUrl.Should().Be("https://developer.paddle.com/errors/shared/some_code");
        thrown.RequestId.Should().Be("req_body");
        thrown.RawResponseBody.Should().Be(ErrorBody);
    }

    [Fact]
    public async Task Validation_errors_carry_field_errors()
    {
        const string body = """{"error":{"type":"request_error","code":"bad_request","detail":"Invalid request.","errors":[{"field":"email","message":"must be a valid email"}]},"meta":{"request_id":"req_1"}}""";
        var client = Client(new StubHttpMessageHandler().Enqueue(HttpStatusCode.BadRequest, body));

        var act = () => client.GetAsync("ctm_1");

        var thrown = (await act.Should().ThrowAsync<PaddleBillingValidationException>()).Which;
        thrown.Errors.Should().ContainSingle();
        thrown.Errors[0].Field.Should().Be("email");
        thrown.Errors[0].Message.Should().Be("must be a valid email");
    }

    [Fact]
    public async Task A_non_json_error_body_still_maps_to_the_status()
    {
        var client = Client(new StubHttpMessageHandler().Enqueue(HttpStatusCode.BadGateway, "<html>bad gateway</html>", "text/html"));

        var act = () => client.GetAsync("ctm_1");

        var thrown = (await act.Should().ThrowAsync<PaddleBillingApiException>()).Which;
        thrown.StatusCode.Should().Be(HttpStatusCode.BadGateway);
        thrown.RawResponseBody.Should().Be("<html>bad gateway</html>");
    }

    [Fact]
    public async Task Retry_after_in_seconds_is_read()
    {
        var client = Client(new StubHttpMessageHandler().Enqueue(_ => RateLimited(new RetryConditionHeaderValue(TimeSpan.FromSeconds(30)))));

        var act = () => client.GetAsync("ctm_1");

        (await act.Should().ThrowAsync<PaddleBillingRateLimitException>()).Which.RetryAfter.Should().Be(TimeSpan.FromSeconds(30));
    }

    [Fact]
    public async Task Retry_after_as_a_date_is_converted_to_a_delay()
    {
        var when = DateTimeOffset.UtcNow.AddMinutes(2);
        var client = Client(new StubHttpMessageHandler().Enqueue(_ => RateLimited(new RetryConditionHeaderValue(when))));

        var act = () => client.GetAsync("ctm_1");

        var retryAfter = (await act.Should().ThrowAsync<PaddleBillingRateLimitException>()).Which.RetryAfter;
        retryAfter.Should().NotBeNull();
        retryAfter!.Value.Should().BeCloseTo(TimeSpan.FromMinutes(2), TimeSpan.FromSeconds(5));
    }

    private static CustomersClient Client(StubHttpMessageHandler handler)
        => new(new HttpClient(handler) { BaseAddress = new Uri("https://api.paddle.com/") });

    private static HttpResponseMessage RateLimited(RetryConditionHeaderValue retryAfter)
    {
        var response = new HttpResponseMessage((HttpStatusCode)429)
        {
            Content = new StringContent(ErrorBody, Encoding.UTF8, "application/json"),
        };
        response.Headers.RetryAfter = retryAfter;
        return response;
    }
}
