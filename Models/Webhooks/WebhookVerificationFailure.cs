namespace PaddleBilling.NET.Models.Webhooks;

/// <summary>Why a <c>Paddle-Signature</c> check failed.</summary>
public enum WebhookVerificationFailure
{
    /// <summary>The check passed, or no reason was given.</summary>
    None = 0,

    /// <summary>The <c>Paddle-Signature</c> header is missing or empty.</summary>
    MissingHeader,

    /// <summary>The header is not in the form <c>ts=&lt;unix&gt;;h1=&lt;hex&gt;</c>.</summary>
    MalformedHeader,

    /// <summary>The timestamp is further from now than <c>WebhookTolerance</c>. Check the server clock, or the request was replayed.</summary>
    TimestampOutOfRange,

    /// <summary>No <c>h1</c> matches the body under any configured secret. Check the secret, and that the body was read unchanged.</summary>
    SignatureMismatch,
}
