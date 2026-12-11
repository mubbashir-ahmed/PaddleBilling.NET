namespace PaddleBilling.NET.Models.Common;

/// <summary>
/// A list response. Paddle uses cursor pagination: follow <see cref="NextCursor"/> while <see cref="HasMore"/> is true.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
public sealed class PaddleBillingListResponse<T>
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingListResponse{T}"/> class.</summary>
    public PaddleBillingListResponse(IReadOnlyList<T> data, string? requestId, PaddleBillingPageInfo? pagination)
    {
        Data = data;
        RequestId = requestId;
        Pagination = pagination;
    }

    /// <summary>The page of entities in <c>data</c>.</summary>
    public IReadOnlyList<T> Data { get; }

    /// <summary>Paddle <c>meta.request_id</c>.</summary>
    public string? RequestId { get; }

    /// <summary><c>meta.pagination</c>. <c>null</c> when the response has none.</summary>
    public PaddleBillingPageInfo? Pagination { get; }

    /// <summary><c>meta.pagination.has_more</c>. <c>false</c> when the response has no pagination.</summary>
    public bool HasMore => Pagination?.HasMore ?? false;

    /// <summary>
    /// The <c>after</c> cursor from <c>meta.pagination.next</c>. Set it as the query's <c>After</c> to get the next page,
    /// or use a <c>ListAll…Async</c> method to page automatically. <c>null</c> when there is no cursor.
    /// </summary>
    public string? NextCursor => Pagination?.NextCursor;
}
