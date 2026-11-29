using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether this entity can be used in Paddle.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<DiscountStatus>))]
public enum DiscountStatus
{
    /// <summary>Entity is active and can be used.</summary>
    [JsonStringEnumMemberName("active")]
    Active,

    /// <summary>Entity is archived, so can't be used.</summary>
    [JsonStringEnumMemberName("archived")]
    Archived,
}
