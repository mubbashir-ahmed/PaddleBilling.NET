using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Aggregation applied to a measure field. Each entity defines which aggregations are allowed for each field. An aggregation that isn't allowed returns invalid_aggregation.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<MetricEntityDefinitionMeasuresItemAggsItem>))]
public enum MetricEntityDefinitionMeasuresItemAggsItem
{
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
