using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether the amounts to be adjusted are inclusive or exclusive of tax. If internal, adjusted amounts are considered to be inclusive of tax. If external, Paddle calculates the tax and adds it to the amounts provided. Only valid for adjustments where the type is partial. If omitted, defaults to internal.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<AdjustmentTaxMode>))]
public enum AdjustmentTaxMode
{
    /// <summary>Amounts are exclusive of tax.</summary>
    [JsonStringEnumMemberName("external")]
    External,

    /// <summary>Amounts are inclusive of tax.</summary>
    [JsonStringEnumMemberName("internal")]
    Internal,
}
