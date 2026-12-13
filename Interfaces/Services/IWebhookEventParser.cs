using PaddleBilling.NET.Exceptions;
using PaddleBilling.NET.Models.Webhooks.Events;

namespace PaddleBilling.NET.Interfaces.Services;

/// <summary>
/// Verifies a Paddle notification and parses it into a typed <see cref="PaddleBillingWebhookEvent"/>.
/// </summary>
public interface IWebhookEventParser
{
    /// <summary>
    /// Parses an already-verified payload. Unknown event names return <see cref="UnknownWebhookEvent"/>.
    /// </summary>
    /// <exception cref="PaddleBillingException">The body is not valid JSON or is missing <c>event_type</c>.</exception>
    PaddleBillingWebhookEvent Parse(string rawBody);

    /// <summary>
    /// Verifies <paramref name="signatureHeader"/> and then parses the body.
    /// </summary>
    /// <exception cref="PaddleBillingWebhookVerificationException">The signature did not match.</exception>
    PaddleBillingWebhookEvent VerifyAndParse(string rawBody, string signatureHeader);

    /// <summary>
    /// Variant of <see cref="VerifyAndParse"/> that returns <c>false</c> instead of throwing when the signature
    /// does not match or the timestamp is outside the tolerance.
    /// </summary>
    /// <exception cref="InvalidOperationException"><c>WebhookSecret</c> is not configured.</exception>
    /// <exception cref="PaddleBillingException">The signature matched, but the body is not valid JSON, is missing
    /// <c>event_type</c>, or its <c>data</c> cannot be read as the event's type.</exception>
    bool TryVerifyAndParse(string rawBody, string signatureHeader, out PaddleBillingWebhookEvent? webhookEvent);
}
