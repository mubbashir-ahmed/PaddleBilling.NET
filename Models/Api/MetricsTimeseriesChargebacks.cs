namespace PaddleBilling.NET.Models;

/// <summary>Chargeback metrics timeseries with count for each datapoint.</summary>
public sealed class MetricsTimeseriesChargebacks
{
    /// <summary>Array of datapoints. Empty if to and from are the same.</summary>
    public IReadOnlyList<MetricsTimeseriesChargebacksTimeseriesItem>? Timeseries { get; set; }

    /// <summary>RFC 3339 datetime string for when this timeseries starts (inclusive).</summary>
    public DateTimeOffset? StartsAt { get; set; }

    /// <summary>RFC 3339 datetime string for when this timeseries ends (exclusive).</summary>
    public DateTimeOffset? EndsAt { get; set; }

    /// <summary>Granularity for this timeseries.</summary>
    public MetricsInterval? Interval { get; set; }

    /// <summary>RFC 3339 datetime string of the last successful data refresh for this metric.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}
