namespace PaddleBilling.NET.Models;

/// <summary>Represents a client-side token entity.</summary>
public sealed class ClientToken
{
    /// <summary>Unique Paddle ID for this client-side token entity, prefixed with ctkn_. Not used for Paddle.js authentication; use token for authentication.</summary>
    public string? Id { get; set; }

    /// <summary>A client-side token, prefixed with test or live depending on the environment of your account. Pass as the token parameter when initializing Paddle.js to authenticate.</summary>
    public string? Token { get; set; }

    /// <summary>Short name of this client-side token. Typically unique and human-identifiable.</summary>
    public string? Name { get; set; }

    /// <summary>Short description of this client-side token. Typically gives details about what the token is used for and where it's used.</summary>
    public string? Description { get; set; }

    /// <summary>Status of this client-side token.</summary>
    public ClientTokenStatus? Status { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? RevokedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}
