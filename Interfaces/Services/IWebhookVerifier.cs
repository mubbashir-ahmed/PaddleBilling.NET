namespace PaddleBilling.NET.Interfaces.Services;

/// <summary>
/// Verifies inbound Paddle notification payloads against the <c>Paddle-Signature</c> header.
/// </summary>
public interface IWebhookVerifier
{
    /// <summary>
    /// Returns <c>true</c> when <paramref name="signatureHeader"/> is a valid HMAC-SHA256
    /// of <c>{timestamp}:{rawBody}</c> and the timestamp is inside the configured tolerance.
    /// </summary>
    bool Verify(string rawBody, string signatureHeader);

    /// <summary>
    /// Overload for a buffered request body.
    /// </summary>
    bool Verify(ReadOnlySpan<byte> rawBody, string signatureHeader);
}
