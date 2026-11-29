using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>DiscountInclude.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<DiscountInclude>))]
public enum DiscountInclude
{
    /// <summary>Include an object for the discount group entity related to this discount.</summary>
    [JsonStringEnumMemberName("discount_group")]
    DiscountGroup,
}
