using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Related entities to include with a product.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ProductInclude>))]
public enum ProductInclude
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Include an array of prices related to this product.</summary>
    [JsonStringEnumMemberName("prices")]
    Prices,
}
