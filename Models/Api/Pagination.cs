namespace PaddleBilling.NET.Models;

/// <summary>Keys used for working with paginated results.</summary>
public sealed class Pagination
{
    /// <summary>Number of entities per page for this response. May differ from the number requested if the requested number is greater than the maximum.</summary>
    public int? PerPage { get; set; }

    /// <summary>URL containing the query parameters of the original request, along with the after parameter that marks the starting point of the next page. Always returned, even if has_more is false.</summary>
    public string? Next { get; set; }

    /// <summary>Whether this response has another page.</summary>
    public bool? HasMore { get; set; }

    /// <summary>Estimated number of entities for this response. For datasets with 100,000 or fewer matches, returns the exact count. For datasets with more than 100,000 matches, returns 100001 to indicate that more than 100,000 entities match. Returns -1 when counting is skipped or couldn't be calculated. Use has_more and next to page through all results rather than relying on estimated_total for an exact count.</summary>
    public int? EstimatedTotal { get; set; }
}
