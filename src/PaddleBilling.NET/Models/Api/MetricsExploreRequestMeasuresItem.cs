namespace PaddleBilling.NET.Models;

/// <summary>A measure to compute: a measure field, optionally with the agg to apply. Each entity defines which aggregations are allowed for each field. Derived measures (aggs: null in the entity's metadata) omit agg. Paddle names the returned measure {agg}_{field}, or {field} for derived measures.</summary>
public sealed class MetricsExploreRequestMeasuresItem
{
    /// <summary>Measure field. An unknown field returns unknown_field.</summary>
    public required string Field { get; set; }

    /// <summary>Aggregation applied to a measure field. Each entity defines which aggregations are allowed for each field. An aggregation that isn't allowed returns invalid_aggregation.</summary>
    public MetricsAggregation? Agg { get; set; }
}
