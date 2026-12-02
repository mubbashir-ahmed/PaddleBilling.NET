using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Field name to filter by.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportFilterCheckoutsName>))]
public enum ReportFilterCheckoutsName
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Filter by checkout creation date. Pass an RFC 3339 datetime string. Combine two checkout_created_at filters with gte and lt operators to scope reports to a specific date range.</summary>
    [JsonStringEnumMemberName("checkout_created_at")]
    CheckoutCreatedAt,

    /// <summary>Filter by customer country. Pass an array of strings containing any valid two-letter ISO 3166-1 alpha-2 country code.</summary>
    [JsonStringEnumMemberName("customer_country_code")]
    CustomerCountryCode,
}
