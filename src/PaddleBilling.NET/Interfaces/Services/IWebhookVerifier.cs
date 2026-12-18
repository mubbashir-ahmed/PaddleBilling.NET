using PaddleBilling.NET.Models.Webhooks;

namespace PaddleBilling.NET.Interfaces.Services;

/// <summary>
/// Verifies inbound Paddle notification payloads against the <c>Paddle-Signature</c> header.
/// </summary>
public interface IWebhookVerifier
{
    /// <summary>
    /// Returns <c>true</c> when <paramref name="signatureHeader"/> is a valid HMAC-SHA256
    /// of <c>{timestamp}:{rawBody}</c> under any configured secret and the timestamp is inside the configured tolerance.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="rawBody"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">No webhook secret is configured.</exception>
    bool Verify(string rawBody, string signatureHeader);

    /// <summary>
    /// Overload for a buffered request body.
    /// </summary>
    /// <exception cref="InvalidOperationException">No webhook secret is configured.</exception>
    bool Verify(ReadOnlySpan<byte> rawBody, string signatureHeader);

    /// <summary>
    /// Like <see cref="Verify(string, string)"/>, and on <c>false</c> says why in <paramref name="failure"/>.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="rawBody"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">No webhook secret is configured.</exception>
    bool Verify(string rawBody, string signatureHeader, out WebhookVerificationFailure failure);

    /// <summary>
    /// Like <see cref="Verify(ReadOnlySpan{byte}, string)"/>, and on <c>false</c> says why in <paramref name="failure"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">No webhook secret is configured.</exception>
    bool Verify(ReadOnlySpan<byte> rawBody, string signatureHeader, out WebhookVerificationFailure failure);
}
