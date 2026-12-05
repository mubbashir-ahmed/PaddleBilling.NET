namespace PaddleBilling.NET.Models;

/// <summary>Request body for creating an API key rotation.</summary>
public sealed class ApiKeyRotationCreate
{
    /// <summary>
    /// Required. How long, in seconds, the old secret keeps working after the new secret is activated (0 to 86400).
    /// Set to 0 to stop the old secret working as soon as the new one is activated.
    /// </summary>
    public int? GracePeriodSeconds { get; set; }

    /// <summary>When the API key should expire after this rotation, applied when the new secret is activated. Leave null to keep the current expiry.</summary>
    public DateTimeOffset? NewKeyExpiresAt { get; set; }
}
