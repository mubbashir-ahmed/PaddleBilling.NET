namespace PaddleBilling.NET.Models;

/// <summary>A single point in a time series: one time bucket and its measure values.</summary>
public sealed class MetricsExploreDataSeriesItemTimeseriesItem
{
    /// <summary>RFC 3339 datetime string or YYYY-MM-DD date for the start of this time bucket, in UTC. The Monday for weekly intervals, and the 1st for monthly intervals.</summary>
    public string? Timestamp { get; set; }

    /// <summary>Measure values for this bucket, keyed by the measure name from fields.measures. Numeric values are strings to preserve precision.</summary>
    public MetricsExploreDataSeriesItemTimeseriesItemMeasures? Measures { get; set; }
}
