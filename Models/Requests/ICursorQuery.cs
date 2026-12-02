namespace PaddleBilling.NET.Models.Requests;

/// <summary>
/// A list query that pages with Paddle's <c>after</c> cursor.
/// </summary>
public interface ICursorQuery
{
    /// <summary>Return entities after this cursor. Use <see cref="Common.PaddleBillingListResponse{T}.NextCursor"/> from the previous page.</summary>
    string? After { get; set; }
}
