using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Interval that a metric query is bucketed by. Buckets are UTC, and weeks start on Monday.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<MetricEntityTimeDimensionIntervalsItem>))]
public enum MetricEntityTimeDimensionIntervalsItem
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Daily buckets.</summary>
    [JsonStringEnumMemberName("day")]
    Day,

    /// <summary>Weekly buckets, starting Monday (UTC).</summary>
    [JsonStringEnumMemberName("week")]
    Week,

    /// <summary>Monthly buckets, starting on the 1st (UTC).</summary>
    [JsonStringEnumMemberName("month")]
    Month,
}
