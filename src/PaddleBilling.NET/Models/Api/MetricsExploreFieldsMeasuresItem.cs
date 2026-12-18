namespace PaddleBilling.NET.Models;

/// <summary>Describes one measure field.</summary>
public sealed class MetricsExploreFieldsMeasuresItem
{
    /// <summary>Generated measure name: {agg}_{field} (e.g. sum_gross_revenue), or just {field} for derived measures (e.g. mrr, checkout_conversion). Matches the keys in each datapoint's measures map.</summary>
    public string? Name { get; set; }

    /// <summary>Value type for the measure.</summary>
    public MetricsFieldType? Type { get; set; }

    /// <summary>Measure field this column was computed from. Omitted for derived measures.</summary>
    public string? Field { get; set; }

    /// <summary>Aggregation applied. Omitted for derived measures (aggs: null in the entity's metadata).</summary>
    public MetricsAggregation? Agg { get; set; }
}
