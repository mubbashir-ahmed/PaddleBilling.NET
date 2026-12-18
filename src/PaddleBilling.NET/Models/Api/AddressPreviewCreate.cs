using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents an address entity when previewing addresses.</summary>
public sealed class AddressPreviewCreate
{
    /// <summary>ZIP or postal code of this address. Include for more accurate tax calculations.</summary>
    public string? PostalCode { get; set; }

    /// <summary>Supported two-letter ISO 3166-1 alpha-2 country code for this address.</summary>
    public required CountryCode CountryCode { get; set; }
}
