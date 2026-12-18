using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How tax is presented for prices to customers in this country by default.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CountryDefinitionTaxMode>))]
public enum CountryDefinitionTaxMode
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Prices are inclusive of tax.</summary>
    [JsonStringEnumMemberName("internal")]
    Internal,

    /// <summary>Prices are exclusive of tax.</summary>
    [JsonStringEnumMemberName("external")]
    External,
}
