using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents an address entity when creating addresses.</summary>
public sealed class AddressCreate
{
    /// <summary>Unique Paddle ID for this address entity, prefixed with add_.</summary>
    public string? Id { get; set; }

    /// <summary>Memorable description for this address.</summary>
    public string? Description { get; set; }

    /// <summary>First line of this address.</summary>
    public string? FirstLine { get; set; }

    /// <summary>Second line of this address.</summary>
    public string? SecondLine { get; set; }

    /// <summary>City of this address.</summary>
    public string? City { get; set; }

    /// <summary>ZIP or postal code of this address. Required for some countries.</summary>
    public string? PostalCode { get; set; }

    /// <summary>State, county, or region of this address.</summary>
    public string? Region { get; set; }

    /// <summary>Supported two-letter ISO 3166-1 alpha-2 country code for this address.</summary>
    public JsonElement? CountryCode { get; set; }

    /// <summary>Your own structured key-value data.</summary>
    public JsonElement? CustomData { get; set; }

    /// <summary>Import information for this entity. null if this entity is not imported.</summary>
    public ImportMeta? ImportMeta { get; set; }
}
