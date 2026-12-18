using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Filter operator for a metric query. Each entity lists the operators valid for each dimension, and an operator that isn't valid for a field returns invalid_operator. Only in is supported.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<MetricEntityDefinitionDimensionsItemFilterOpsItem>))]
public enum MetricEntityDefinitionDimensionsItemFilterOpsItem
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>In the supplied list of values.</summary>
    [JsonStringEnumMemberName("in")]
    In,
}
