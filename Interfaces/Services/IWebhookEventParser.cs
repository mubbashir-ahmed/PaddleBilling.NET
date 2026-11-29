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
    /// Non-throwing variant of <see cref="VerifyAndParse"/>. Returns <c>false</c> when the signature does not match.
    /// </summary>
    bool TryVerifyAndParse(string rawBody, string signatureHeader, out PaddleBillingWebhookEvent? webhookEvent);
}
