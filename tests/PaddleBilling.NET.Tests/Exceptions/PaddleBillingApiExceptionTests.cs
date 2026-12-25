using System.Net;
using PaddleBilling.NET.Exceptions;

namespace PaddleBilling.NET.Tests.Exceptions;

public class PaddleBillingApiExceptionTests
{
    private static readonly PaddleBillingFieldError[] FieldErrors = [new("name", "required")];

    [Fact]
    public void ErrorInfo_defaults_to_empty_field_errors()
    {
        var info = new PaddleBillingErrorInfo();

        info.Errors.Should().NotBeNull().And.BeEmpty();
        info.Type.Should().BeNull();
        info.RawResponseBody.Should().BeNull();
    }

    [Fact]
    public void The_new_constructor_exposes_the_error_info()
    {
        var info = Info();

        var exception = new PaddleBillingApiException(HttpStatusCode.InternalServerError, "boom", info);

        exception.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        exception.Message.Should().Be("boom");
        exception.Error.Should().BeSameAs(info);
        exception.RawResponseBody.Should().Be("{}");
        exception.RequestId.Should().Be("req_1");
        exception.ErrorType.Should().Be("request_error");
        exception.ErrorCode.Should().Be("invalid_field");
        exception.DocumentationUrl.Should().Be("https://developer.paddle.com/errors");
    }

    [Fact]
    public void The_message_only_constructor_has_an_empty_error_info()
    {
        var exception = new PaddleBillingApiException(HttpStatusCode.BadGateway, "boom");

        exception.Error.Should().NotBeNull();
        exception.Error.Errors.Should().BeEmpty();
        exception.RequestId.Should().BeNull();
    }

    [Fact]
    public void A_null_error_info_is_rejected()
    {
        var act = () => new PaddleBillingApiException(HttpStatusCode.BadGateway, "boom", (PaddleBillingErrorInfo)null!);

        act.Should().Throw<ArgumentNullException>().WithParameterName("error");
    }

    [Fact]
    public void The_new_subclass_constructors_set_their_status_and_error_info()
    {
        var info = Info();

        new PaddleBillingValidationException("m", info).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        new PaddleBillingAuthenticationException("m", info).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        new PaddleBillingForbiddenException("m", info).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        new PaddleBillingNotFoundException("m", info).StatusCode.Should().Be(HttpStatusCode.NotFound);
        new PaddleBillingConflictException("m", info).StatusCode.Should().Be(HttpStatusCode.Conflict);

        var rateLimit = new PaddleBillingRateLimitException("m", TimeSpan.FromSeconds(2), info);
        rateLimit.StatusCode.Should().Be((HttpStatusCode)429);
        rateLimit.RetryAfter.Should().Be(TimeSpan.FromSeconds(2));
        rateLimit.Error.Should().BeSameAs(info);

        new PaddleBillingValidationException("m", info).Errors.Should().ContainSingle().Which.Field.Should().Be("name");
        new PaddleBillingValidationException("m").Errors.Should().BeEmpty();
        new PaddleBillingRateLimitException("m").RetryAfter.Should().BeNull();
    }

#pragma warning disable CS0618 // The obsolete constructors must keep working until they are removed.
    [Fact]
    public void The_obsolete_constructors_still_fill_the_error_info()
    {
        var exception = new PaddleBillingApiException(
            HttpStatusCode.InternalServerError, "boom", "{}", "req_1", "request_error", "invalid_field", "https://developer.paddle.com/errors");
        exception.Error.RawResponseBody.Should().Be("{}");
        exception.Error.RequestId.Should().Be("req_1");
        exception.Error.Type.Should().Be("request_error");
        exception.Error.Code.Should().Be("invalid_field");
        exception.Error.DocumentationUrl.Should().Be("https://developer.paddle.com/errors");
        exception.Error.Detail.Should().BeNull();

        var validation = new PaddleBillingValidationException("m", FieldErrors, "{}", "req_1");
        validation.Errors.Should().ContainSingle().Which.Message.Should().Be("required");
        validation.Error.RequestId.Should().Be("req_1");

        var rateLimit = new PaddleBillingRateLimitException("m", TimeSpan.FromSeconds(2), "{}", "req_1");
        rateLimit.RetryAfter.Should().Be(TimeSpan.FromSeconds(2));
        rateLimit.Error.RawResponseBody.Should().Be("{}");

        new PaddleBillingAuthenticationException("m", "{}", "req_1").Error.RequestId.Should().Be("req_1");
        new PaddleBillingForbiddenException("m", "{}", "req_1").Error.RequestId.Should().Be("req_1");
        new PaddleBillingNotFoundException("m", "{}", "req_1").Error.RequestId.Should().Be("req_1");
        new PaddleBillingConflictException("m", "{}", "req_1").Error.RequestId.Should().Be("req_1");
    }
#pragma warning restore CS0618

    private static PaddleBillingErrorInfo Info() => new(
        type: "request_error",
        code: "invalid_field",
        detail: "Request does not pass validation.",
        documentationUrl: "https://developer.paddle.com/errors",
        requestId: "req_1",
        errors: FieldErrors,
        rawResponseBody: "{}");
}
