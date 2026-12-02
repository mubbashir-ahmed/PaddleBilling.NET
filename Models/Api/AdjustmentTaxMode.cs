using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether the amounts to be adjusted are inclusive or exclusive of tax. If internal, adjusted amounts are considered to be inclusive of tax. If external, Paddle calculates the tax and adds it to the amounts provided. Only valid for adjustments where the type is partial. If omitted, defaults to internal.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<AdjustmentTaxMode>))]
public enum AdjustmentTaxMode
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Amounts are exclusive of tax.</summary>
    [JsonStringEnumMemberName("external")]
    External,

    /// <summary>Amounts are inclusive of tax.</summary>
    [JsonStringEnumMemberName("internal")]
    Internal,
}
