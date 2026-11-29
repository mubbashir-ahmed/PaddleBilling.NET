namespace PaddleBilling.NET.Models;

/// <summary>A successful Explore query response: the result set plus pagination metadata.</summary>
public sealed class MetricsExploreResponse
{
    /// <summary>Result set for an Explore query: a self-describing schema plus one timeseries per segment, with optional totals.</summary>
    public MetricsExploreData? Data { get; set; }

    /// <summary>Information about this response.</summary>
    public MetricsExplorePaginatedMeta? Meta { get; set; }
}
