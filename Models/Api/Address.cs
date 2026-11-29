using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents an address entity.</summary>
public sealed class Address
{
    /// <summary>Unique Paddle ID for this address entity, prefixed with add_.</summary>
    public string? Id { get; set; }

    /// <summary>Paddle ID for the customer related to this address, prefixed with ctm_.</summary>
    public string? CustomerId { get; set; }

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

    /// <summary>Whether this entity can be used in Paddle.</summary>
    public Status? Status { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Import information for this entity. null if this entity is not imported.</summary>
    public ImportMeta? ImportMeta { get; set; }
}
