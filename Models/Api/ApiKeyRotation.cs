namespace PaddleBilling.NET.Models;

/// <summary>
/// A rotation of an API key's secret. Creating a rotation issues a new secret; the old secret keeps working
/// until the new one is first used, then for <see cref="GracePeriodSeconds"/> more.
/// </summary>
public sealed class ApiKeyRotation
{
    /// <summary>Unique Paddle ID for this API key rotation entity, prefixed with apkrot_.</summary>
    public string? Id { get; set; }

    /// <summary>Paddle ID of the API key this rotation is for, prefixed with apikey_.</summary>
    public string? ApiKeyId { get; set; }

    /// <summary>
    /// The new API key secret. In the response to creating a rotation it is the full secret: store it securely,
    /// as you can't retrieve it again. When getting or listing rotations it is obfuscated, and webhooks don't include it.
    /// </summary>
    public string? NewKey { get; set; }

    /// <summary>How long, in seconds, the old secret keeps working after the new secret is activated. The new secret is activated the first time it's used to authenticate a request.</summary>
    public int? GracePeriodSeconds { get; set; }

    /// <summary>RFC 3339 datetime string of when the API key should expire after this rotation. Applied when the new secret is activated. null keeps the API key's current expiry.</summary>
    public DateTimeOffset? NewKeyExpiresAt { get; set; }

    /// <summary>RFC 3339 datetime string of when the old secret stops working. null until the new secret is activated.</summary>
    public DateTimeOffset? ExpiresAt { get; set; }

    /// <summary>Status of this API key rotation.</summary>
    public ApiKeyRotationStatus? Status { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}
