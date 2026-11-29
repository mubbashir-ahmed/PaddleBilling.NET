using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How tax is calculated for this price.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<TaxMode>))]
public enum TaxMode
{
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
