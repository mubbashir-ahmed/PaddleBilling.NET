namespace PaddleBilling.NET.Models;

/// <summary>A single datapoint in a chargeback metrics timeseries.</summary>
public sealed class MetricsTimeseriesChargebacksTimeseriesItem
{
    /// <summary>RFC 3339 datetime string for this datapoint.</summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>Number of chargebacks for this datapoint.</summary>
    public int? Count { get; set; }
}
