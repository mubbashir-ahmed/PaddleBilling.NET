namespace PaddleBilling.NET.Models;

/// <summary>One segment (dimension combination) and its full time series. per_page caps the number of series, never the number of datapoints within a series.</summary>
public sealed class MetricsExploreDataSeriesItem
{
    /// <summary>Dimension values for this segment, keyed by a subset of the requested dimensions. Empty for a result with no breakdown applied.</summary>
    public MetricsExploreDataSeriesItemDimensions? Dimensions { get; set; }

    /// <summary>Time series for this segment. One entry per time bucket, ordered chronologically.</summary>
    public IReadOnlyList<MetricsExploreDataSeriesItemTimeseriesItem>? Timeseries { get; set; }
}
