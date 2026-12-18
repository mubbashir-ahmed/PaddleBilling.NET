using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Field name to filter by.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportFilterBalanceName>))]
public enum ReportFilterBalanceName
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Filter by balance change updated date. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("updated_at")]
    UpdatedAt,
}
