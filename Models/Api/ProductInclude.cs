using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>ProductInclude.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ProductInclude>))]
public enum ProductInclude
{
    /// <summary>Include an array of prices related to this product.</summary>
    [JsonStringEnumMemberName("prices")]
    Prices,
}
