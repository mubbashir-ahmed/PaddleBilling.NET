using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Filter operator for a metric query. Each entity lists the operators valid for each dimension, and an operator that isn't valid for a field returns invalid_operator. Only in is supported.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<MetricEntityDefinitionDimensionsItemFilterOpsItem>))]
public enum MetricEntityDefinitionDimensionsItemFilterOpsItem
{
    /// <summary>In the supplied list of values.</summary>
    [JsonStringEnumMemberName("in")]
    In,
}
