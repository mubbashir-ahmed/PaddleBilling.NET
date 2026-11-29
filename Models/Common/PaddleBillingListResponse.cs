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

    /// <summary><c>meta.pagination.has_more</c>.</summary>
    public bool HasMore { get; }

    /// <summary>
    /// <c>meta.pagination.estimated_total</c>. <c>-1</c> means the count was skipped.
    /// </summary>
    public int? EstimatedTotal { get; }
}
