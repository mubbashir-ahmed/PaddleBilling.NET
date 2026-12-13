namespace PaddleBilling.NET.Models;

/// <summary>An order_by entry. Sorts by a measure or a dimension. No field may be repeated.</summary>
public sealed class MetricsExploreRequestOrderByItem
{
    /// <summary>Measure or dimension to order by.</summary>
    public required string Field { get; set; }

    /// <summary>Sort direction.</summary>
    public required MetricsSortDirection Dir { get; set; }
}
