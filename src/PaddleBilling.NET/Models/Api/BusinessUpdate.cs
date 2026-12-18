using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a business entity when updating businesses.</summary>
public sealed class BusinessUpdate
{
    /// <summary>Name of this business.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Name { get; set; }

    /// <summary>Company number for this business.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? CompanyNumber { get; set; }

    /// <summary>Tax or VAT Number for this business.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? TaxIdentifier { get; set; }

    /// <summary>Whether this entity can be used in Paddle.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<Status>? Status { get; set; }

    /// <summary>List of contacts related to this business, typically used for sending invoices.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<IReadOnlyList<BusinessUpdateContactsItem>>? Contacts { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<JsonElement>? CustomData { get; set; }
}
