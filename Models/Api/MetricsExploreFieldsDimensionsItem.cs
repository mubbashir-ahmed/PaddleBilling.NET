namespace PaddleBilling.NET.Models;

/// <summary>Describes one dimension field, in the same order as the request dimensions.</summary>
public sealed class MetricsExploreFieldsDimensionsItem
{
    /// <summary>Dimension identifier. Matches the keys in each series' dimensions map.</summary>
    public string? Name { get; set; }

    /// <summary>Value type for the dimension.</summary>
    public MetricsFieldType? Type { get; set; }
}
