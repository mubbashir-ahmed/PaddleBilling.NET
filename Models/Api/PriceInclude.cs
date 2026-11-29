using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>PriceInclude.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<PriceInclude>))]
public enum PriceInclude
{
    /// <summary>Include an object with the product related to this price.</summary>
    [JsonStringEnumMemberName("product")]
    Product,
}
