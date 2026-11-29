using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Default setting of how tax is calculated for prices. Used when prices have a tax_mode of account_setting.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<DefaultTaxMode>))]
public enum DefaultTaxMode
{
    /// <summary>Prices are exclusive of tax.</summary>
    [JsonStringEnumMemberName("exclusive")]
    Exclusive,

    /// <summary>Prices are inclusive of tax.</summary>
    [JsonStringEnumMemberName("inclusive")]
    Inclusive,

    /// <summary>Prices are inclusive or exclusive of tax, depending on the country of the transaction.</summary>
    [JsonStringEnumMemberName("location")]
    Location,
}
