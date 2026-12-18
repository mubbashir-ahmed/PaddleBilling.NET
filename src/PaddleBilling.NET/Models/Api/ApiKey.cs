namespace PaddleBilling.NET.Models;

/// <summary>An API key. The key itself is always obfuscated: Paddle only shows the full key when it is created or rotated.</summary>
public sealed class ApiKey
{
    /// <summary>Unique Paddle ID for this API key entity, prefixed with apikey_.</summary>
    public string? Id { get; set; }

    /// <summary>Short name of this API key. Typically unique and human-identifiable.</summary>
    public string? Name { get; set; }

    /// <summary>Short description of this API key. Typically gives details about what the API key is used for and where it's used.</summary>
    public string? Description { get; set; }

    /// <summary>An obfuscated version of this API key, prefixed with pdl_ and containing _apikey_.</summary>
    public string? Key { get; set; }

    /// <summary>Status of this API key.</summary>
    public ApiKeyStatus? Status { get; set; }

    /// <summary>Permissions granted to this API key, such as <c>transaction.read</c> or <c>customer.write</c>. null for legacy API keys, whose access doesn't come from permissions.</summary>
    public IReadOnlyList<string>? Permissions { get; set; }

    /// <summary>RFC 3339 datetime string of when this API key was first exposed. null if never exposed.</summary>
    public DateTimeOffset? ExposedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this API key expires. null if it never expires.</summary>
    public DateTimeOffset? ExpiresAt { get; set; }

    /// <summary>Whether this API key can be rotated with <c>CreateRotationAsync</c>. null in webhooks for events that occurred before this field was introduced.</summary>
    public bool? Rotatable { get; set; }

    /// <summary>RFC 3339 datetime string of when this API key was last used (accurate to within 1 hour). null if never used.</summary>
    public DateTimeOffset? LastUsedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}
