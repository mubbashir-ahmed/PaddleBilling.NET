using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportTypeProductsPrices>))]
public enum ReportTypeProductsPrices
{
    /// <summary>Products and prices reports contain information about your products and prices. May include non-catalog products and prices.</summary>
    [JsonStringEnumMemberName("products_prices")]
    ProductsPrices,
}
