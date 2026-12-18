namespace PaddleBilling.NET.Models;

/// <summary>A JSON query against a single metric entity. Results are automatically scoped to your account.</summary>
public sealed class MetricsExploreRequest
{
    /// <summary>Entity name for the metric to query. One metric per request. An unknown value, including subscriptions in sandbox, returns unknown_entity.</summary>
    public required MetricEntity Entity { get; set; }

    /// <summary>RFC 3339 datetime string or YYYY-MM-DD date for the start of the range, interpreted at 00:00 UTC. Inclusive. Must be within the metric's max_lookback_days, otherwise Paddle returns max_lookback_exceeded.</summary>
    public required string From { get; set; }

    /// <summary>RFC 3339 datetime string or YYYY-MM-DD date for the end of the range, interpreted at 00:00 UTC. Exclusive. Clamped to the current time if in the future.</summary>
    public required string To { get; set; }

    /// <summary>One or more measures to compute.</summary>
    public required IReadOnlyList<MetricsExploreRequestMeasuresItem> Measures { get; set; }

    /// <summary>Interval that results are bucketed by. Every query is bucketed, so each entry in timeseries carries a timestamp.</summary>
    public MetricsBucketInterval? Interval { get; set; }

    /// <summary>Dimensions to group results by. Each combination of values returns as a segment. timestamp is implied by interval, so don't include it here.</summary>
    public IReadOnlyList<string>? Dimensions { get; set; }

    /// <summary>Filters to narrow results by dimension. Multiple filters are combined, so results must match all of them.</summary>
    public IReadOnlyList<MetricsExploreRequestFiltersItem>? Filters { get; set; }

    /// <summary>Ordering. Required when you pass dimensions, because it decides which segments land on the page. Omitting it on a query with dimensions returns invalid_field.</summary>
    public IReadOnlyList<MetricsExploreRequestOrderByItem>? OrderBy { get; set; }

    /// <summary>Number of segments returned per page, not datapoints. Each segment carries its complete timeseries. Paddle returns the maximum if you request more, so check meta.pagination.per_page to see how many came back. A page can hold at most 10,000 datapoints (per_page multiplied by the time buckets in your range), otherwise Paddle returns too_many_datapoints. Default: 5; Maximum: 50.</summary>
    public int? PerPage { get; set; }
}
