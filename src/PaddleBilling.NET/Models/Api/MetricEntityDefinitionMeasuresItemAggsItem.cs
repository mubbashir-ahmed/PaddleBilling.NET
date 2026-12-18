using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Aggregation applied to a measure field. Each entity defines which aggregations are allowed for each field. An aggregation that isn't allowed returns invalid_aggregation.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<MetricEntityDefinitionMeasuresItemAggsItem>))]
public enum MetricEntityDefinitionMeasuresItemAggsItem
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Count of rows.</summary>
    [JsonStringEnumMemberName("count")]
    Count,

    /// <summary>Count of distinct values.</summary>
    [JsonStringEnumMemberName("count_distinct")]
    CountDistinct,

    /// <summary>Sum of values.</summary>
    [JsonStringEnumMemberName("sum")]
    Sum,
}
