namespace PaddleBilling.NET.Models.Common;

/// <summary>
/// A single-resource Paddle response: the entity plus the request id from <c>meta</c>.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
public sealed class PaddleBillingResponse<T>
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingResponse{T}"/> class.</summary>
    public PaddleBillingResponse(T data, string? requestId)
        : this(data, requestId, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingResponse{T}"/> class.</summary>
    public PaddleBillingResponse(T data, string? requestId, PaddleBillingPageInfo? pagination)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        RequestId = requestId;
        Pagination = pagination;
    }

    /// <summary>The entity returned in <c>data</c>. Never <c>null</c>: a response without data throws <see cref="Exceptions.PaddleBillingApiException"/>.</summary>
    public T Data { get; }

    /// <summary>Paddle <c>meta.request_id</c>.</summary>
    public string? RequestId { get; }

    /// <summary>
    /// <c>meta.pagination</c>, for the few single-envelope endpoints that page their result
    /// (for example <c>POST /metrics/explore</c>). <c>null</c> when the response has none.
    /// </summary>
    public PaddleBillingPageInfo? Pagination { get; }
}
