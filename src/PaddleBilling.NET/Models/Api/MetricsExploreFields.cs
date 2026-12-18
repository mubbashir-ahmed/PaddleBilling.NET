namespace PaddleBilling.NET.Models;

/// <summary>Describes the dimension and measure fields in this result, so you can format and parse values without knowing the entity in advance.</summary>
public sealed class MetricsExploreFields
{
    /// <summary>One entry per requested dimension.</summary>
    public IReadOnlyList<MetricsExploreFieldsDimensionsItem>? Dimensions { get; set; }

    /// <summary>One entry per requested measure.</summary>
    public IReadOnlyList<MetricsExploreFieldsMeasuresItem>? Measures { get; set; }
}
