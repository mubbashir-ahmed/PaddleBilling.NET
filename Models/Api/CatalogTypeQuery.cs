using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of item. Standard items are considered part of your catalog and are shown in the Paddle dashboard.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CatalogTypeQuery>))]
public enum CatalogTypeQuery
{
    /// <summary>Return items where the type is custom. Returned items can be considered non-catalog items. They're typically created for a specific transaction or subscription. Not returned when listing via API or shown in the Paddle dashboard.</summary>
    [JsonStringEnumMemberName("custom")]
    Custom,

    /// <summary>Return items where the type is standard. Returned items can be considered part of your catalog and reused across transactions and subscriptions easily.</summary>
    [JsonStringEnumMemberName("standard")]
    Standard,
}
