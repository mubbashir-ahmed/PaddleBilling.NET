namespace PaddleBilling.NET.Models;

/// <summary>A measure field you can select and aggregate when querying this entity.</summary>
public sealed class MetricEntityDefinitionMeasuresItem
{
    /// <summary>Measure identifier.</summary>
    public string? Name { get; set; }

    /// <summary>Value type for the measure.</summary>
    public MetricsFieldType? Type { get; set; }

    /// <summary>Allowed aggregations for this measure. null means the field is returned as-is and cannot be aggregated.</summary>
    public IReadOnlyList<MetricEntityDefinitionMeasuresItemAggsItem>? Aggs { get; set; }
}
