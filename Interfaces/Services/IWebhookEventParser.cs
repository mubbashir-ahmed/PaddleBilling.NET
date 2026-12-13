using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Models.Webhooks.Events;

namespace PaddleBilling.NET.Interfaces.Services;

/// <summary>
/// Verifies a Paddle notification and parses it into a typed <see cref="PaddleBillingWebhookEvent"/>.
/// </summary>
/// <remarks>
/// Prefer the byte and stream overloads when you have the raw request body: turning bytes into a string and back
/// can change them (a byte order mark is dropped, invalid UTF-8 is replaced), and then a genuine signature fails.
/// </remarks>
public interface IWebhookEventParser
{
    /// <summary>
    /// Parses an already-verified payload. Unknown event names return <see cref="UnknownWebhookEvent"/>.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="rawBody"/> is <c>null</c>.</exception>
    /// <exception cref="PaddleBillingWebhookParseException">The body is not valid JSON, is missing <c>event_type</c>,
    /// or its <c>data</c> cannot be read as the event's type.</exception>
    PaddleBillingWebhookEvent Parse(string rawBody);

    /// <summary>
    /// Parses an already-verified UTF-8 payload. Unknown event names return <see cref="UnknownWebhookEvent"/>.
    /// </summary>
    /// <exception cref="PaddleBillingWebhookParseException">The body is not valid JSON, is missing <c>event_type</c>,
    /// or its <c>data</c> cannot be read as the event's type.</exception>
    PaddleBillingWebhookEvent Parse(ReadOnlySpan<byte> rawBody);

    /// <summary>
    /// Verifies <paramref name="signatureHeader"/> and then parses the body.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="rawBody"/> is <c>null</c>.</exception>
    /// <exception cref="PaddleBillingWebhookVerificationException">The header is missing or malformed, the timestamp is
    /// outside the tolerance, or the signature did not match. <see cref="PaddleBillingWebhookVerificationException.Failure"/> says which.</exception>
    /// <exception cref="PaddleBillingWebhookParseException">The signature matched, but the body cannot be read.</exception>
    /// <exception cref="InvalidOperationException">No webhook secret is configured.</exception>
    PaddleBillingWebhookEvent VerifyAndParse(string rawBody, string signatureHeader);

    /// <summary>
    /// Verifies <paramref name="signatureHeader"/> against the raw UTF-8 body and then parses it.
    /// </summary>
    /// <exception cref="PaddleBillingWebhookVerificationException">The header is missing or malformed, the timestamp is
    /// outside the tolerance, or the signature did not match. <see cref="PaddleBillingWebhookVerificationException.Failure"/> says which.</exception>
    /// <exception cref="PaddleBillingWebhookParseException">The signature matched, but the body cannot be read.</exception>
    /// <exception cref="InvalidOperationException">No webhook secret is configured.</exception>
    PaddleBillingWebhookEvent VerifyAndParse(ReadOnlySpan<byte> rawBody, string signatureHeader);

    /// <summary>
    /// Reads <paramref name="rawBody"/> to the end, such as an ASP.NET Core <c>Request.Body</c>, then verifies and parses it.
    /// The stream is not disposed.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="rawBody"/> is <c>null</c>.</exception>
    /// <exception cref="PaddleBillingWebhookVerificationException">The header is missing or malformed, the timestamp is
    /// outside the tolerance, or the signature did not match. <see cref="PaddleBillingWebhookVerificationException.Failure"/> says which.</exception>
    /// <exception cref="PaddleBillingWebhookParseException">The signature matched, but the body cannot be read.</exception>
    /// <exception cref="InvalidOperationException">No webhook secret is configured.</exception>
    Task<PaddleBillingWebhookEvent> VerifyAndParseAsync(Stream rawBody, string signatureHeader, CancellationToken cancellationToken = default);

    /// <summary>
    /// Variant of <see cref="VerifyAndParse(string, string)"/> that returns <c>false</c> instead of throwing when the
    /// header is missing or malformed, the signature does not match, or the timestamp is outside the tolerance.
    /// </summary>
    /// <exception cref="InvalidOperationException">No webhook secret is configured.</exception>
    /// <exception cref="PaddleBillingWebhookParseException">The signature matched, but the body is not valid JSON, is missing
    /// <c>event_type</c>, or its <c>data</c> cannot be read as the event's type.</exception>
    bool TryVerifyAndParse(string rawBody, string signatureHeader, out PaddleBillingWebhookEvent? webhookEvent);

    /// <summary>
    /// Variant of <see cref="VerifyAndParse(ReadOnlySpan{byte}, string)"/> that returns <c>false</c> instead of throwing when
    /// the header is missing or malformed, the signature does not match, or the timestamp is outside the tolerance.
    /// </summary>
    /// <exception cref="InvalidOperationException">No webhook secret is configured.</exception>
    /// <exception cref="PaddleBillingWebhookParseException">The signature matched, but the body is not valid JSON, is missing
    /// <c>event_type</c>, or its <c>data</c> cannot be read as the event's type.</exception>
    bool TryVerifyAndParse(ReadOnlySpan<byte> rawBody, string signatureHeader, out PaddleBillingWebhookEvent? webhookEvent);
}
