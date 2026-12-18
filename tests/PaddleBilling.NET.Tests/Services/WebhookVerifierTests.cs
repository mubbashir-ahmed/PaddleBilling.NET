using System.Security.Cryptography;
using System.Text;
using PaddleBilling.NET.Configurations;
using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Models.Webhooks;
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

    [Theory]
    [InlineData(long.MinValue)]
    [InlineData(long.MaxValue)]
    [InlineData(-1L)]
    public void Verify_rejects_extreme_timestamps_without_throwing(long timestamp)
    {
        var verifier = Create(TimeSpan.FromMinutes(5));
        var ts = timestamp.ToString(System.Globalization.CultureInfo.InvariantCulture);

        verifier.Verify(Body, Signature(ts, Body)).Should().BeFalse();
    }

    [Fact]
    public void Verify_rejects_a_timestamp_that_wraps_when_subtracted()
    {
        var verifier = Create(TimeSpan.FromMinutes(5));
        var ts = unchecked(long.MinValue + DateTimeOffset.UtcNow.ToUnixTimeSeconds()).ToString(System.Globalization.CultureInfo.InvariantCulture);

        verifier.Verify(Body, Signature(ts, Body)).Should().BeFalse();
    }

    [Fact]
    public void Verify_rejects_a_timestamp_beyond_the_tolerance_in_the_future()
    {
        var verifier = Create(TimeSpan.FromSeconds(5));
        var future = DateTimeOffset.UtcNow.AddMinutes(10).ToUnixTimeSeconds().ToString();

        verifier.Verify(Body, Signature(future, Body)).Should().BeFalse();
    }

    [Fact]
    public void Verify_accepts_any_matching_h1_during_secret_rotation()
    {
        var verifier = Create(TimeSpan.FromMinutes(5));
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        var header = Signature(timestamp, Body);
        var rotated = "ts=" + timestamp + ";h1=" + new string('0', 64) + header.Substring(header.IndexOf(";", StringComparison.Ordinal));

        verifier.Verify(Body, rotated).Should().BeTrue();
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("zz")]
    [InlineData("")]
    public void Verify_rejects_malformed_signatures(string h1)
    {
        var verifier = Create(TimeSpan.FromMinutes(5));
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

        verifier.Verify(Body, "ts=" + timestamp + ";h1=" + h1).Should().BeFalse();
    }

    [Fact]
    public void Verify_span_overload_matches_the_string_overload()
    {
        var verifier = Create(TimeSpan.FromMinutes(5));
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        var bytes = Encoding.UTF8.GetBytes(Body);

        verifier.Verify(bytes.AsSpan(), Signature(timestamp, Body)).Should().BeTrue();
        verifier.Verify(bytes.AsSpan(0, bytes.Length - 1), Signature(timestamp, Body)).Should().BeFalse();
    }

    [Fact]
    public void Verify_accepts_a_signature_from_any_configured_secret()
    {
        var verifier = Create(new PaddleBillingOptions
        {
            WebhookSecret = "whsec_other",
            WebhookSecrets = ["whsec_third", Secret],
            WebhookTolerance = TimeSpan.FromMinutes(5),
        });
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

        verifier.Verify(Body, Signature(timestamp, Body)).Should().BeTrue();
        verifier.Verify(Body, Signature(timestamp, Body, "whsec_unknown"), out var failure).Should().BeFalse();
        failure.Should().Be(WebhookVerificationFailure.SignatureMismatch);
    }

    [Fact]
    public void Verify_accepts_a_secrets_list_without_a_single_secret()
    {
        var verifier = Create(new PaddleBillingOptions { WebhookSecrets = [Secret], WebhookTolerance = TimeSpan.FromMinutes(5) });
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

        verifier.Verify(Body, Signature(timestamp, Body)).Should().BeTrue();
    }

    [Theory]
    [InlineData(null, WebhookVerificationFailure.MissingHeader)]
    [InlineData(" ", WebhookVerificationFailure.MissingHeader)]
    [InlineData("garbage", WebhookVerificationFailure.MalformedHeader)]
    [InlineData("h1=abcd", WebhookVerificationFailure.MalformedHeader)]
    [InlineData("ts=abc;h1=abcd", WebhookVerificationFailure.MalformedHeader)]
    [InlineData("ts=1;h1=zz", WebhookVerificationFailure.MalformedHeader)]
    [InlineData("ts=1;h1=a bc", WebhookVerificationFailure.MalformedHeader)]
    [InlineData("ts=1;h1=ab c", WebhookVerificationFailure.MalformedHeader)]
    [InlineData("ts=1;h1=abcd", WebhookVerificationFailure.TimestampOutOfRange)]
    public void Verify_reports_why_a_header_failed(string? header, WebhookVerificationFailure expected)
    {
        var verifier = Create(TimeSpan.FromMinutes(5));

        verifier.Verify(Body, header!, out var failure).Should().BeFalse();
        failure.Should().Be(expected);
        verifier.Verify(Encoding.UTF8.GetBytes(Body).AsSpan(), header!, out var spanFailure).Should().BeFalse();
        spanFailure.Should().Be(expected);
    }

    [Fact]
    public void Verify_reports_a_signature_mismatch_and_none_on_success()
    {
        var verifier = Create(TimeSpan.FromMinutes(5));
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

        verifier.Verify(Body + " ", Signature(timestamp, Body), out var mismatch).Should().BeFalse();
        mismatch.Should().Be(WebhookVerificationFailure.SignatureMismatch);
        verifier.Verify(Body, Signature(timestamp, Body), out var none).Should().BeTrue();
        none.Should().Be(WebhookVerificationFailure.None);
    }

    [Fact]
    public void Verify_accepts_an_uppercase_hex_signature()
    {
        var verifier = Create(TimeSpan.FromMinutes(5));
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        var header = Signature(timestamp, Body);
        var hex = header.Substring(header.IndexOf("h1=", StringComparison.Ordinal) + 3);

        verifier.Verify(Body, "ts=" + timestamp + ";h1=" + hex.ToUpperInvariant()).Should().BeTrue();
    }

    [Fact]
    public void Verify_throws_for_a_missing_secret_before_looking_at_the_header()
    {
        var verifier = Create(new PaddleBillingOptions { WebhookSecrets = [" "] });

        var act = () => verifier.Verify(Body, "not a header");

        act.Should().Throw<InvalidOperationException>().WithMessage("*WebhookSecret*");
    }

    [Fact]
    public void Verify_rounds_a_fractional_tolerance_up()
    {
        var verifier = Create(TimeSpan.FromSeconds(1.5));

        // Retry if the clock ticks over a second mid-check, which would make the timestamp 3 seconds old.
        bool accepted;
        long before, after;
        do
        {
            before = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var twoSecondsAgo = (before - 2).ToString(System.Globalization.CultureInfo.InvariantCulture);
            accepted = verifier.Verify(Body, Signature(twoSecondsAgo, Body));
            after = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
        while (before != after);

        accepted.Should().BeTrue();
    }

    [Theory]
    [InlineData(null, WebhookVerificationFailure.MissingHeader)]
    [InlineData("ts=1;h1=abcd", WebhookVerificationFailure.TimestampOutOfRange)]
    public void VerifyAndParse_throws_with_the_failure_reason(string? header, WebhookVerificationFailure expected)
    {
        var parser = new WebhookEventParser(Create(TimeSpan.FromMinutes(5)));

        var act = () => parser.VerifyAndParse(Body, header!);

        act.Should().Throw<PaddleBillingWebhookVerificationException>().Which.Failure.Should().Be(expected);
    }

    private static WebhookVerifier Create(TimeSpan tolerance)
        => Create(new PaddleBillingOptions
        {
            WebhookSecret = Secret,
            WebhookTolerance = tolerance,
        });

    private static WebhookVerifier Create(PaddleBillingOptions options)
    {
        var monitor = Substitute.For<IOptionsMonitor<PaddleBillingOptions>>();
        monitor.CurrentValue.Returns(options);
        return new WebhookVerifier(monitor);
    }

    private static string Signature(string timestamp, string body, string secret = Secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(timestamp + ":" + body));
        var hex = new StringBuilder(hash.Length * 2);
        foreach (var value in hash)
        {
            hex.Append(value.ToString("x2"));
        }

        return "ts=" + timestamp + ";h1=" + hex;
    }
}
