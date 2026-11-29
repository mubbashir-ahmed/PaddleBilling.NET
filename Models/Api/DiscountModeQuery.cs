using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>DiscountModeQuery.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<DiscountModeQuery>))]
public enum DiscountModeQuery
{
    /// <summary>Return entities where the mode is standard. Returned entities can be considered part of your catalog and reused across transactions and subscriptions easily.</summary>
    [JsonStringEnumMemberName("standard")]
    Standard,

    /// <summary>Return entities where the mode is custom. Returned entities can be considered non-catalog. They can be created via the API, or by Paddle for checkout recovery discounts. Not shown in the Paddle dashboard.</summary>
    [JsonStringEnumMemberName("custom")]
    Custom,
}
