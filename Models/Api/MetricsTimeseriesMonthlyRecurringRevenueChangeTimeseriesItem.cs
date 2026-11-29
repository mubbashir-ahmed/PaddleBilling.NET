namespace PaddleBilling.NET.Models;

/// <summary>A single datapoint in a monthly recurring revenue metrics timeseries. Used by both MRR and MRR change endpoints.</summary>
public sealed class MetricsTimeseriesMonthlyRecurringRevenueChangeTimeseriesItem
{
    /// <summary>RFC 3339 datetime string for this datapoint.</summary>
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>Amount for this datapoint in the lowest denomination for a currency.</summary>
    public string? Amount { get; set; }
}
