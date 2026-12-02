using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of item. Standard items are considered part of your catalog and are shown in the Paddle dashboard.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CatalogType>))]
public enum CatalogType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Non-catalog item. Typically created for a specific transaction or subscription. Not returned when listing or shown in the Paddle dashboard.</summary>
    [JsonStringEnumMemberName("custom")]
    Custom,

    /// <summary>Standard item. Can be considered part of your catalog and reused across transactions and subscriptions easily.</summary>
    [JsonStringEnumMemberName("standard")]
    Standard,
}
