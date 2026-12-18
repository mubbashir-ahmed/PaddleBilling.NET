namespace PaddleBilling.NET.Models;

/// <summary>Result set for an Explore query: a self-describing schema plus one timeseries per segment, with optional totals.</summary>
public sealed class MetricsExploreData
{
    /// <summary>Entity name for the metric that was queried.</summary>
    public MetricEntity? Entity { get; set; }

    /// <summary>Time bucketing applied to the result.</summary>
    public MetricsBucketInterval? Interval { get; set; }

    /// <summary>Three-letter ISO 4217 currency code for values in the response. Derived from your balance currency. Omitted when the response has no currency values.</summary>
    public CurrencyCode? CurrencyCode { get; set; }

    /// <summary>RFC 3339 datetime string of the start of the queried range, in UTC. Matches the from in your request.</summary>
    public DateTimeOffset? StartsAt { get; set; }

    /// <summary>RFC 3339 datetime string of the end of the queried range, in UTC. Matches the to in your request, clamped to the current time if it's in the future.</summary>
    public DateTimeOffset? EndsAt { get; set; }

    /// <summary>RFC 3339 datetime string of when the data behind this metric was last refreshed, in UTC. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Describes the dimension and measure fields in this result.</summary>
    public MetricsExploreFields? Fields { get; set; }

    /// <summary>One entry per segment (dimension combination), each carrying its full time series. Capped by per_page.</summary>
    public IReadOnlyList<MetricsExploreDataSeriesItem>? Series { get; set; }
}
