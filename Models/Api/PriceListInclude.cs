using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>PriceListInclude.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<PriceListInclude>))]
public enum PriceListInclude
{
    /// <summary>Include an object with the product related to this price.</summary>
    [JsonStringEnumMemberName("product")]
    Product,
}
