using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether this entity can be used in Paddle.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<DiscountStatus>))]
public enum DiscountStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Entity is active and can be used.</summary>
    [JsonStringEnumMemberName("active")]
    Active,

    /// <summary>Entity is archived, so can't be used.</summary>
    [JsonStringEnumMemberName("archived")]
    Archived,
}
