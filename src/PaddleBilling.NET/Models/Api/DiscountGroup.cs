namespace PaddleBilling.NET.Models;

/// <summary>Represents a discount group entity.</summary>
public sealed class DiscountGroup
{
    /// <summary>Unique Paddle ID for this discount group, prefixed with dsg_.</summary>
    public string? Id { get; set; }

    /// <summary>Unique name of this discount group, typically something short and memorable for categorization. Not shown to customers.</summary>
    public string? Name { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    public Status? Status { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Import information for this entity. null if this entity is not imported.</summary>
    public ImportMeta? ImportMeta { get; set; }
}
