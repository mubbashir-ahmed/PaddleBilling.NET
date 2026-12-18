using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportTypeProductsPrices>))]
public enum ReportTypeProductsPrices
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Products and prices reports contain information about your products and prices. May include non-catalog products and prices.</summary>
    [JsonStringEnumMemberName("products_prices")]
    ProductsPrices,
}
