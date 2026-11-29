namespace PaddleBilling.NET.Models;

/// <summary>Pagination state for the list of segments. Because this operation paginates with POST, next is a URL carrying an after query parameter. Send the same request body to it to get the next page.</summary>
public sealed class MetricsExplorePagination
{
    /// <summary>Number of series per page for this response. May differ from the number requested if the requested number is greater than the maximum.</summary>
    public int? PerPage { get; set; }

    /// <summary>URL for the next page, including the after query parameter. Always returned, even when has_more is false. Re-POST the unchanged query body to this URL. Use has_more to decide whether another page exists.</summary>
    public string? Next { get; set; }

    /// <summary>Whether this response has another page.</summary>
    public bool? HasMore { get; set; }

    /// <summary>Total number of series for this response. Returns the exact count, even when the query's result set was truncated by its 1,000,000 row cap.</summary>
    public int? EstimatedTotal { get; set; }
}
