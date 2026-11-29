using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether this entity can be used in Paddle.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<DiscountStatusQuery>))]
public enum DiscountStatusQuery
{
    /// <summary>Return discounts where the status is active. Returned discounts are active and can be used.</summary>
    [JsonStringEnumMemberName("active")]
    Active,

    /// <summary>Return discounts where the status is archived. Returned discounts are archived, so can't be used.</summary>
    [JsonStringEnumMemberName("archived")]
    Archived,
}
