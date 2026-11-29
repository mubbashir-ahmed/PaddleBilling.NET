namespace PaddleBilling.NET.Models;

/// <summary>Information about this response.</summary>
public sealed class MetricsExplorePaginatedMeta
{
    /// <summary>Unique ID for the request relating to this response. Provide this when contacting Paddle support about a specific request.</summary>
    public string? RequestId { get; set; }

    /// <summary>Pagination state for the list of segments. Because this operation paginates with POST, next is a URL carrying an after query parameter. Send the same request body to it to get the next page.</summary>
    public MetricsExplorePagination? Pagination { get; set; }
}
