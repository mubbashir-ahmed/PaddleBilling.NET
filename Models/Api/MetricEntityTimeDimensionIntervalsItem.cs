using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Interval that a metric query is bucketed by. Buckets are UTC, and weeks start on Monday.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<MetricEntityTimeDimensionIntervalsItem>))]
public enum MetricEntityTimeDimensionIntervalsItem
{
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
