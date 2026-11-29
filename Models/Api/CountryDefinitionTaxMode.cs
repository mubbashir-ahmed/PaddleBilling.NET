using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How tax is presented for prices to customers in this country by default.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CountryDefinitionTaxMode>))]
public enum CountryDefinitionTaxMode
{
    /// <summary>Prices are inclusive of tax.</summary>
    [JsonStringEnumMemberName("internal")]
    Internal,

    /// <summary>Prices are exclusive of tax.</summary>
    [JsonStringEnumMemberName("external")]
    External,
}
