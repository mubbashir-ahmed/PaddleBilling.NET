namespace PaddleBilling.NET.Models;

/// <summary>A filter applied to a dimensional field. With the in operator, value is the array of values to match.</summary>
public sealed class MetricsExploreRequestFiltersItem
{
    /// <summary>Dimension field to filter on. An unknown field returns unknown_field.</summary>
    public required string Field { get; set; }

    /// <summary>Comparison operator. Must be valid for the field, otherwise invalid_operator. Only in is supported for now.</summary>
    public MetricsFilterOperator Op { get; set; } = MetricsFilterOperator.In;

    /// <summary>The array of values to match for the in operator.</summary>
    public required IReadOnlyList<string> Value { get; set; }
}
