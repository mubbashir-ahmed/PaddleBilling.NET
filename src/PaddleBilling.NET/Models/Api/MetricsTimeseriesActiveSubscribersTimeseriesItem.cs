namespace PaddleBilling.NET.Models;

/// <summary>A single datapoint in an active subscribers metrics timeseries.</summary>
public sealed class MetricsTimeseriesActiveSubscribersTimeseriesItem
{
    /// <summary>RFC 3339 datetime string for this datapoint.</summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>Number of active subscribers for this datapoint.</summary>
    public int? Count { get; set; }
}
