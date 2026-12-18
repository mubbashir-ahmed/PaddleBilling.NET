namespace PaddleBilling.NET.Models;

/// <summary>A dimension field available to group and filter a metric by.</summary>
public sealed class MetricEntityDefinitionDimensionsItem
{
    /// <summary>Dimension identifier.</summary>
    public string? Name { get; set; }

    /// <summary>Value type for the dimension.</summary>
    public MetricsFieldType? Type { get; set; }

    /// <summary>Filter operators supported for this dimension.</summary>
    public IReadOnlyList<MetricEntityDefinitionDimensionsItemFilterOpsItem>? FilterOps { get; set; }

    /// <summary>Whether the dimension can hold more than one value per record. When true, a single record can appear under more than one value, so a breakdown on this dimension can total more than the figure with no breakdown applied. false if omitted.</summary>
    public bool? MultiValued { get; set; }
}
