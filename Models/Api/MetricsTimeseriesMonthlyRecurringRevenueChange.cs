namespace PaddleBilling.NET.Models;

/// <summary>Monthly recurring revenue change metrics timeseries with amount for each datapoint.</summary>
public sealed class MetricsTimeseriesMonthlyRecurringRevenueChange
{
    /// <summary>Supported three-letter ISO 4217 currency code for this metric. Returned in your primary balance currency, converted using the exchange rate at the time of each transaction. If your primary balance currency changes, amounts continue to be returned in the previous currency until the next payout period begins.</summary>
    public CurrencyCode? CurrencyCode { get; set; }

    /// <summary>Array of datapoints. Empty if to and from are the same.</summary>
    public IReadOnlyList<MetricsTimeseriesMonthlyRecurringRevenueChangeTimeseriesItem>? Timeseries { get; set; }

    /// <summary>RFC 3339 datetime string for when this timeseries starts (inclusive).</summary>
    public DateTimeOffset? StartsAt { get; set; }

    /// <summary>RFC 3339 datetime string for when this timeseries ends (exclusive).</summary>
    public DateTimeOffset? EndsAt { get; set; }

    /// <summary>Granularity for this timeseries.</summary>
    public MetricsInterval? Interval { get; set; }

    /// <summary>RFC 3339 datetime string of the last successful data refresh for this metric.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }
}
