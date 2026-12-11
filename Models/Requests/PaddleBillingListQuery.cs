namespace PaddleBilling.NET.Models.Requests;

/// <summary>
/// Base type for list queries that page with Paddle's cursor and take the standard paging parameters:
/// <c>after</c>, <c>per_page</c>, <c>order_by</c>, and the <c>Skip-Count</c> header.
/// </summary>
/// <remarks>
/// Each derived query's remarks give the fields it can be ordered by and its page size limits.
/// </remarks>
public abstract class PaddleBillingListQuery : PaddleBillingQuery, ICursorQuery
{
    /// <summary>
    /// Return entities after the specified Paddle ID. Set it from <see cref="Common.PaddleBillingListResponse{T}.NextCursor"/>
    /// to get the next page.
    /// </summary>
    public string? After { get; set; }

    /// <summary>
    /// How many entities to return per page. Paddle returns its maximum if a larger number is requested;
    /// check <see cref="Common.PaddleBillingPageInfo.PerPage"/> in the response to see how many were returned.
    /// </summary>
    public int? PerPage { get; set; }

    /// <summary>
    /// Order returned entities by a field and direction (<c>[ASC]</c> or <c>[DESC]</c>), for example <c>id[ASC]</c>.
    /// </summary>
    public string? OrderBy { get; set; }

    /// <summary>
    /// Set to <c>true</c> to skip the count query. <see cref="Common.PaddleBillingPageInfo.EstimatedTotal"/> is then <c>-1</c>
    /// instead of an exact count.
    /// </summary>
    public bool? SkipCount { get; set; }

    /// <inheritdoc />
    protected sealed override void WriteCore(QueryStringBuilder builder)
    {
        builder.Add("after", After);
        builder.Add("per_page", PerPage);
        builder.Add("order_by", OrderBy);
        WriteFilters(builder);
    }

    /// <summary>Override to append the query's own filter parameters.</summary>
    protected virtual void WriteFilters(QueryStringBuilder builder)
    {
    }

    /// <inheritdoc />
    protected override void ApplyHeadersCore(HttpRequestMessage request)
    {
        if (SkipCount == true)
        {
            request.Headers.TryAddWithoutValidation("Skip-Count", "true");
        }
    }
}
