using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Sort direction for a metric ordering.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<MetricsSortDirection>))]
public enum MetricsSortDirection
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Ascending order.</summary>
    [JsonStringEnumMemberName("asc")]
    Asc,

    /// <summary>Descending order.</summary>
    [JsonStringEnumMemberName("desc")]
    Desc,
}
