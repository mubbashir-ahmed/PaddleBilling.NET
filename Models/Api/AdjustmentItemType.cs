using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of adjustment for this transaction item. tax adjustments are automatically created by Paddle. Include amount when creating a partial adjustment.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<AdjustmentItemType>))]
public enum AdjustmentItemType
{
    /// <summary>Full total for this transaction item is adjusted.</summary>
    [JsonStringEnumMemberName("full")]
    Full,

    /// <summary>Part of this transaction item is adjusted. Include amount to specify the partial amount adjusted.</summary>
    [JsonStringEnumMemberName("partial")]
    Partial,

    /// <summary>Tax for this transaction item is adjusted. Created automatically by Paddle.</summary>
    [JsonStringEnumMemberName("tax")]
    Tax,

    /// <summary>A prorated amount for this transaction item is adjusted. Created automatically by Paddle in some cases when making changes to a subscription.</summary>
    [JsonStringEnumMemberName("proration")]
    Proration,
}
