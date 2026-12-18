using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of adjustment. Use full to adjust the grand total for the related transaction. Include an items array when creating a partial adjustment. If omitted, defaults to partial.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<AdjustmentType>))]
public enum AdjustmentType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>The grand total for the related transaction is adjusted.</summary>
    [JsonStringEnumMemberName("full")]
    Full,

    /// <summary>Some line items for the related transaction are adjusted. Requires items.</summary>
    [JsonStringEnumMemberName("partial")]
    Partial,
}
