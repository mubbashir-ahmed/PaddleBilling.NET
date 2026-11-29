using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a business entity when creating businesses.</summary>
public sealed class BusinessCreate
{
    /// <summary>Unique Paddle ID for this business entity, prefixed with biz_.</summary>
    public string? Id { get; set; }

    /// <summary>Name of this business.</summary>
    public string? Name { get; set; }

    /// <summary>Company number for this business.</summary>
    public string? CompanyNumber { get; set; }

    /// <summary>Tax or VAT Number for this business.</summary>
    public string? TaxIdentifier { get; set; }

    /// <summary>List of contacts related to this business, typically used for sending invoices.</summary>
    public IReadOnlyList<BusinessCreateContactsItem>? Contacts { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Import information for this entity. null if this entity is not imported.</summary>
    public ImportMeta? ImportMeta { get; set; }
}
