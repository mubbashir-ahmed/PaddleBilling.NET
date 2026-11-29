using System.Security.Cryptography;
using System.Text;
using PaddleBilling.NET.Configurations;
using PaddleBilling.NET.Models.Webhooks.Events;
using PaddleBilling.NET.Services;
using Microsoft.Extensions.Options;

namespace PaddleBilling.NET.Tests.Services;

public class WebhookVerifierTests
{
    private const string Secret = "whsec_test";
    private const string Body = """{"event_id":"evt_test","event_type":"transaction.created","occurred_at":"2024-01-02T03:04:05Z","notification_id":"ntf_test","data":{"id":"txn_test"}}""";

    [Fact]
    public void Verify_accepts_a_current_signature()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        var verifier = Create(TimeSpan.FromMinutes(5));

        verifier.Verify(Body, Signature(timestamp, Body)).Should().BeTrue();
    }

    [Fact]
    public void Verify_rejects_a_stale_timestamp()
    {
        var verifier = Create(TimeSpan.FromSeconds(5));
        var stale = DateTimeOffset.UtcNow.AddMinutes(-10).ToUnixTimeSeconds().ToString();

        verifier.Verify(Body, Signature(stale, Body)).Should().BeFalse();
    }

    [Fact]
    public void Verify_rejects_a_tampered_body()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        var verifier = Create(TimeSpan.FromMinutes(5));

        verifier.Verify(Body + " ", Signature(timestamp, Body)).Should().BeFalse();
    }

    [Fact]
    public void Verify_throws_when_the_secret_is_missing()
    {
        var monitor = Substitute.For<IOptionsMonitor<PaddleBillingOptions>>();
        monitor.CurrentValue.Returns(new PaddleBillingOptions { WebhookTolerance = TimeSpan.FromMinutes(5) });
        var verifier = new WebhookVerifier(monitor);

        var act = () => verifier.Verify(Body, "ts=1;h1=ab");

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void TryVerifyAndParse_returns_a_typed_transaction_event()
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        var parser = new WebhookEventParser(Create(TimeSpan.FromMinutes(5)));

        parser.TryVerifyAndParse(Body, Signature(timestamp, Body), out var webhookEvent).Should().BeTrue();

        var created = webhookEvent.Should().BeOfType<TransactionCreatedEvent>().Subject;
        created.EventId.Should().Be("evt_test");
        created.EventType.Should().Be(WebhookEventNames.TransactionCreated);
        created.NotificationId.Should().Be("ntf_test");
        created.Data.Should().NotBeNull();
        created.Data!.Id.Should().Be("txn_test");
    }

    [Fact]
    public void Parse_unknown_event_preserves_the_raw_payload()
    {
        var parser = new WebhookEventParser(Create(TimeSpan.FromMinutes(5)));
        const string body = """{"event_id":"evt_x","event_type":"not.a.real.event","occurred_at":"2024-01-02T03:04:05Z","notification_id":"ntf_x","data":{"id":"abc"}}""";

        var webhookEvent = parser.Parse(body);

        var unknown = webhookEvent.Should().BeOfType<UnknownWebhookEvent>().Subject;
        unknown.EventType.Should().Be("not.a.real.event");
        unknown.RawData.GetProperty("id").GetString().Should().Be("abc");
    }

    private static WebhookVerifier Create(TimeSpan tolerance)
    {
        var monitor = Substitute.For<IOptionsMonitor<PaddleBillingOptions>>();
        monitor.CurrentValue.Returns(new PaddleBillingOptions
        {
            WebhookSecret = Secret,
            WebhookTolerance = tolerance,
        });
        return new WebhookVerifier(monitor);
    }

    private static string Signature(string timestamp, string body)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(Secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(timestamp + ":" + body));
        var hex = new StringBuilder(hash.Length * 2);
        foreach (var value in hash)
        {
            hex.Append(value.ToString("x2"));
        }

        return "ts=" + timestamp + ";h1=" + hex;
    }
}
