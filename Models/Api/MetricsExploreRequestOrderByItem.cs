namespace PaddleBilling.NET.Models;

/// <summary>An order_by entry. Sorts by a measure or a dimension. No field may be repeated.</summary>
public sealed class MetricsExploreRequestOrderByItem
{
    /// <summary>Measure or dimension to order by.</summary>
    public string? Field { get; set; }

    /// <summary>Sort direction.</summary>
    public MetricsSortDirection? Dir { get; set; }
}
