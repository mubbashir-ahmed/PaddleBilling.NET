using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of item. Standard items are considered part of your catalog and are shown in the Paddle dashboard.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CatalogType>))]
public enum CatalogType
{
    /// <summary>Non-catalog item. Typically created for a specific transaction or subscription. Not returned when listing or shown in the Paddle dashboard.</summary>
    [JsonStringEnumMemberName("custom")]
    Custom,

    /// <summary>Standard item. Can be considered part of your catalog and reused across transactions and subscriptions easily.</summary>
    [JsonStringEnumMemberName("standard")]
    Standard,
}
