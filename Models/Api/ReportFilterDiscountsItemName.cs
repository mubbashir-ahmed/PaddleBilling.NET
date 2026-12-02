using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Field name to filter by.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportFilterDiscountsItemName>))]
public enum ReportFilterDiscountsItemName
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Filter by discount type. Pass an array of strings containing any valid value for the type field against a discount.</summary>
    [JsonStringEnumMemberName("type")]
    Type,

    /// <summary>Filter by discount status. Pass an array of strings containing any valid value for the status field against a discount.</summary>
    [JsonStringEnumMemberName("status")]
    Status,

    /// <summary>Filter by discount updated date. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("updated_at")]
    UpdatedAt,
}
