using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How tax is calculated for this price.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<TaxMode>))]
public enum TaxMode
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Prices use the setting from your account.</summary>
    [JsonStringEnumMemberName("account_setting")]
    AccountSetting,

    /// <summary>Prices are exclusive of tax.</summary>
    [JsonStringEnumMemberName("external")]
    External,

    /// <summary>Prices are inclusive of tax.</summary>
    [JsonStringEnumMemberName("internal")]
    Internal,

    /// <summary>Prices are inclusive or exclusive of tax, depending on the country of the transaction.</summary>
    [JsonStringEnumMemberName("location")]
    Location,
}
