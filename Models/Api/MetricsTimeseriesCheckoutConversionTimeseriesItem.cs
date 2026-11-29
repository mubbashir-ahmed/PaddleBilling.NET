namespace PaddleBilling.NET.Models;

/// <summary>A single datapoint in a checkout conversion metrics timeseries.</summary>
public sealed class MetricsTimeseriesCheckoutConversionTimeseriesItem
{
    /// <summary>RFC 3339 datetime string for this datapoint.</summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>Total number of checkouts in this period.</summary>
    public int? Count { get; set; }

    /// <summary>Number of checkouts completed in this period.</summary>
    public int? CompletedCount { get; set; }

    /// <summary>Conversion rate for this period. Calculated by dividing completed_count by count.</summary>
    public string? Rate { get; set; }
}
