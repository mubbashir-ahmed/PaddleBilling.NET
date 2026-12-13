using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using PaddleBilling.NET.Configurations;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Models.Webhooks;
using PaddleBilling.NET.Models.Webhooks.Events;
using PaddleBilling.NET.Services;
using Microsoft.Extensions.Options;

namespace PaddleBilling.NET.Tests.Services;

public class WebhookEventParserTests
{
    private const string Secret = "whsec_test";
    private const string Body = """{"event_id":"evt_test","event_type":"transaction.created","occurred_at":"2024-01-02T03:04:05Z","notification_id":"ntf_test","data":{"id":"txn_test","future_field":"kept"}}""";

    [Fact]
    public void A_typed_event_keeps_the_raw_data()
    {
        var created = Parser().Parse(Body).Should().BeOfType<TransactionCreatedEvent>().Subject;

        created.Data!.Id.Should().Be("txn_test");
        created.RawData.GetProperty("future_field").GetString().Should().Be("kept");
    }

    [Fact]
    public void Invalid_json_throws_a_parse_exception_with_the_body()
    {
        const string body = "{not json";

        var act = () => Parser().Parse(body);

        var ex = act.Should().Throw<PaddleBillingWebhookParseException>().Which;
        ex.RawBody.Should().Be(body);
        ex.EventType.Should().BeNull();
        ex.InnerException.Should().BeAssignableTo<JsonException>();
    }

    [Fact]
    public void A_missing_event_type_throws_a_parse_exception_with_the_event_id()
    {
        const string body = """{"event_id":"evt_1","data":{}}""";

        var act = () => Parser().Parse(Encoding.UTF8.GetBytes(body).AsSpan());

        var ex = act.Should().Throw<PaddleBillingWebhookParseException>().Which;
        ex.EventId.Should().Be("evt_1");
        ex.RawBody.Should().Be(body);
        ex.Message.Should().Contain("event_type");
    }

    [Fact]
    public void Data_that_does_not_match_the_event_type_throws_with_the_event_details()
    {
        const string body = """{"event_id":"evt_2","event_type":"transaction.created","data":"not an object"}""";

        var act = () => Parser().Parse(body);

        var ex = act.Should().Throw<PaddleBillingWebhookParseException>().Which;
        ex.EventType.Should().Be("transaction.created");
        ex.EventId.Should().Be("evt_2");
        ex.RawBody.Should().Be(body);
        ex.InnerException.Should().BeAssignableTo<JsonException>();
    }

    [Fact]
    public void A_parse_exception_is_still_a_paddle_billing_exception()
    {
        var act = () => Parser().Parse("[]");

        act.Should().Throw<PaddleBillingException>();
    }

    [Fact]
    public void The_byte_overloads_verify_the_original_bytes()
    {
        // é is two bytes in UTF-8, so this checks the signature covers the bytes as sent.
        var bytes = Encoding.UTF8.GetBytes(Body.Replace("kept", "café"));
        var header = Signature(bytes);
        var parser = Parser();

        parser.VerifyAndParse(bytes.AsSpan(), header).Should().BeOfType<TransactionCreatedEvent>()
            .Which.RawData.GetProperty("future_field").GetString().Should().Be("café");
        parser.TryVerifyAndParse(bytes.AsSpan(), header, out var webhookEvent).Should().BeTrue();
        webhookEvent.Should().BeOfType<TransactionCreatedEvent>();
        parser.TryVerifyAndParse(bytes.AsSpan(0, bytes.Length - 1), header, out var tampered).Should().BeFalse();
        tampered.Should().BeNull();
    }

    [Fact]
    public void The_byte_overload_throws_with_the_failure_reason()
    {
        var bytes = Encoding.UTF8.GetBytes(Body);

        var act = () => Parser().VerifyAndParse(bytes.AsSpan(), "ts=1;h1=abcd");

        act.Should().Throw<PaddleBillingWebhookVerificationException>()
            .Which.Failure.Should().Be(WebhookVerificationFailure.TimestampOutOfRange);
    }

    [Fact]
    public async Task VerifyAndParseAsync_reads_the_stream_and_leaves_it_open()
    {
        var bytes = Encoding.UTF8.GetBytes(Body);
        using var stream = new MemoryStream(bytes);

        var webhookEvent = await Parser().VerifyAndParseAsync(stream, Signature(bytes));

        webhookEvent.Should().BeOfType<TransactionCreatedEvent>().Which.EventId.Should().Be("evt_test");
        stream.CanRead.Should().BeTrue();
    }

    [Fact]
    public async Task VerifyAndParseAsync_rejects_a_bad_signature()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Body));

        var act = () => Parser().VerifyAndParseAsync(stream, "");

        (await act.Should().ThrowAsync<PaddleBillingWebhookVerificationException>())
            .Which.Failure.Should().Be(WebhookVerificationFailure.MissingHeader);
    }

    [Fact]
    public async Task VerifyAndParseAsync_honours_cancellation()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(Body));
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        var act = () => Parser().VerifyAndParseAsync(stream, "", cancellation.Token);

        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    private static WebhookEventParser Parser()
    {
        var monitor = Substitute.For<IOptionsMonitor<PaddleBillingOptions>>();
        monitor.CurrentValue.Returns(new PaddleBillingOptions { WebhookSecret = Secret, WebhookTolerance = TimeSpan.FromMinutes(5) });
        return new WebhookEventParser(new WebhookVerifier(monitor));
    }

    private static string Signature(byte[] body)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(System.Globalization.CultureInfo.InvariantCulture);
        var signed = Encoding.UTF8.GetBytes(timestamp + ":").Concat(body).ToArray();
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(Secret));
        var hex = new StringBuilder();
        foreach (var value in hmac.ComputeHash(signed))
        {
            hex.Append(value.ToString("x2", System.Globalization.CultureInfo.InvariantCulture));
        }

        return "ts=" + timestamp + ";h1=" + hex;
    }
}
