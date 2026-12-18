namespace PaddleBilling.NET.Models;

/// <summary>Metadata describing a single queryable metric entity.</summary>
public sealed class MetricEntityDefinition
{
    /// <summary>Entity name for this metric. Pass it as the entity when you query.</summary>
    public MetricEntity? Entity { get; set; }

    /// <summary>The metric's time axis and allowed bucketing.</summary>
    public MetricEntityTimeDimension? TimeDimension { get; set; }

    /// <summary>Dimensions available to group and filter this metric by.</summary>
    public IReadOnlyList<MetricEntityDefinitionDimensionsItem>? Dimensions { get; set; }

    /// <summary>Measures available to select and aggregate.</summary>
    public IReadOnlyList<MetricEntityDefinitionMeasuresItem>? Measures { get; set; }
}
