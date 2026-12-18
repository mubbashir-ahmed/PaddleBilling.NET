using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Related entities to include with a discount.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<DiscountInclude>))]
public enum DiscountInclude
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Include an object for the discount group entity related to this discount.</summary>
    [JsonStringEnumMemberName("discount_group")]
    DiscountGroup,
}
