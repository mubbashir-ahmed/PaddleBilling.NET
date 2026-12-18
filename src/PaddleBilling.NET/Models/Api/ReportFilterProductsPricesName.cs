using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Field name to filter by.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportFilterProductsPricesName>))]
public enum ReportFilterProductsPricesName
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Filter by product status. Pass an array of strings containing any valid value for the status field against a product.</summary>
    [JsonStringEnumMemberName("product_status")]
    ProductStatus,

    /// <summary>Filter by price status. Pass an array of strings containing any valid value for the status field against a price.</summary>
    [JsonStringEnumMemberName("price_status")]
    PriceStatus,

    /// <summary>Filter by product type. Pass an array of strings containing any valid value for the type field against a product.</summary>
    [JsonStringEnumMemberName("product_type")]
    ProductType,

    /// <summary>Filter by price type. Pass an array of strings containing any valid value for the type field against a price.</summary>
    [JsonStringEnumMemberName("price_type")]
    PriceType,

    /// <summary>Filter by product updated_at date. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("product_updated_at")]
    ProductUpdatedAt,

    /// <summary>Filter by price updated_at date. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("price_updated_at")]
    PriceUpdatedAt,
}
