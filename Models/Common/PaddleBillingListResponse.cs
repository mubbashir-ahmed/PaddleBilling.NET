namespace PaddleBilling.NET.Models.Common;

/// <summary>
/// A list response. Paddle uses cursor pagination: follow <see cref="Next"/> while <see cref="HasMore"/> is true.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
public sealed class PaddleBillingListResponse<T>
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingListResponse{T}"/> class.</summary>
    public PaddleBillingListResponse(
        IReadOnlyList<T> data,
        string? requestId,
        int? perPage,
        string? next,
        bool hasMore,
        int? estimatedTotal)
    {
        Data = data;
        RequestId = requestId;
        PerPage = perPage;
        Next = next;
        HasMore = hasMore;
        EstimatedTotal = estimatedTotal;
    }

    /// <summary>The page of entities in <c>data</c>.</summary>
    public IReadOnlyList<T> Data { get; }

    /// <summary>Paddle <c>meta.request_id</c>.</summary>
    public string? RequestId { get; }

    /// <summary><c>meta.pagination.per_page</c>.</summary>
    public int? PerPage { get; }

    /// <summary><c>meta.pagination.next</c>. Present even when <see cref="HasMore"/> is false.</summary>
    public string? Next { get; }

    /// <summary>
    /// The <c>after</c> cursor from <see cref="Next"/>. Set it as the query's <c>After</c> to get the next page,
    /// or use a <c>ListAll…Async</c> method to page automatically. <c>null</c> when <see cref="Next"/> has no cursor.
    /// </summary>
    public string? NextCursor => ParseCursor(Next);

    /// <summary><c>meta.pagination.has_more</c>.</summary>
    public bool HasMore { get; }

    /// <summary>
    /// <c>meta.pagination.estimated_total</c>. <c>-1</c> means the count was skipped.
    /// </summary>
    public int? EstimatedTotal { get; }

    private static string? ParseCursor(string? next)
    {
        if (string.IsNullOrEmpty(next))
        {
            return null;
        }

        var start = next!.IndexOf('?');
        if (start < 0)
        {
            return null;
        }

        foreach (var pair in next.Substring(start + 1).Split('&'))
        {
            var separator = pair.IndexOf('=');
            if (separator > 0 && pair.Substring(0, separator) == "after")
            {
                var value = Uri.UnescapeDataString(pair.Substring(separator + 1));
                return value.Length == 0 ? null : value;
            }
        }

        return null;
    }
}
