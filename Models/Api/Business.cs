using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a business entity.</summary>
public sealed class Business
{
    /// <summary>Unique Paddle ID for this business entity, prefixed with biz_.</summary>
    public string? Id { get; set; }

    /// <summary>Paddle ID for the customer related to this business, prefixed with ctm_.</summary>
    public string? CustomerId { get; set; }

    /// <summary>Name of this business.</summary>
    public string? Name { get; set; }

    /// <summary>Company number for this business.</summary>
    public string? CompanyNumber { get; set; }

    /// <summary>Tax or VAT Number for this business.</summary>
    public string? TaxIdentifier { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    public Status? Status { get; set; }

    /// <summary>List of contacts related to this business, typically used for sending invoices.</summary>
    public IReadOnlyList<BusinessContactsItem2>? Contacts { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Import information for this entity. null if this entity is not imported.</summary>
    public ImportMeta? ImportMeta { get; set; }
}
