namespace PaddleBilling.NET.Models;

/// <summary>Information about this response.</summary>
public sealed class PaginatedMeta
{
    /// <summary>Unique ID for the request relating to this response. Provide this when contacting Paddle support about a specific request.</summary>
    public string? RequestId { get; set; }

    /// <summary>Keys used for working with paginated results.</summary>
    public Pagination? Pagination { get; set; }
}
