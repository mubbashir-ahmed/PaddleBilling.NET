using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Default setting of how tax is calculated for prices. Used when prices have a tax_mode of account_setting.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<DefaultTaxMode>))]
public enum DefaultTaxMode
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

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
