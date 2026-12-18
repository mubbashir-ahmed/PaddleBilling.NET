namespace PaddleBilling.NET.Models;

/// <summary>A single datapoint in a revenue metrics timeseries.</summary>
public sealed class MetricsTimeseriesRevenueTimeseriesItem
{
    /// <summary>RFC 3339 datetime string for this datapoint.</summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>Amount for this datapoint in the lowest denomination for a currency.</summary>
    public string? Amount { get; set; }

    /// <summary>Number of transactions for this datapoint.</summary>
    public int? Count { get; set; }
}
