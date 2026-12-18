using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="PaddleBilling.NET.Models.Requests.ListPricesQuery.Include"/>.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<PriceListInclude>))]
public enum PriceListInclude
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Include an object with the product related to this price.</summary>
    [JsonStringEnumMemberName("product")]
    Product,
}
