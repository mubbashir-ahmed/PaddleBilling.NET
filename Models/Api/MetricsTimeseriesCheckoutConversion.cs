namespace PaddleBilling.NET.Models;

/// <summary>Checkout conversion metrics timeseries with count, completed count, and rate for each datapoint.</summary>
public sealed class MetricsTimeseriesCheckoutConversion
{
    /// <summary>Array of datapoints. Empty if to and from are the same.</summary>
    public IReadOnlyList<MetricsTimeseriesCheckoutConversionTimeseriesItem>? Timeseries { get; set; }

    /// <summary>RFC 3339 datetime string for when this timeseries starts (inclusive).</summary>
    public DateTimeOffset? StartsAt { get; set; }

    /// <summary>RFC 3339 datetime string for when this timeseries ends (exclusive).</summary>
    public DateTimeOffset? EndsAt { get; set; }

    /// <summary>Granularity for this timeseries.</summary>
    public MetricsInterval? Interval { get; set; }

    /// <summary>RFC 3339 datetime string of the last successful data refresh for this metric.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}
