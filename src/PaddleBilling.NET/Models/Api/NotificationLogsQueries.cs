using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /notifications/{notification_id}/logs</c>.</summary>
public sealed class ListNotificationLogsQuery : PaddleBillingQuery, ICursorQuery
{
    /// <summary>Return entities after the specified Paddle ID when working with paginated endpoints. Used in the meta.pagination.next URL in responses for list operations.</summary>
    public string? After { get; set; }

    /// <summary>Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</summary>
    public int? PerPage { get; set; }

    /// <summary>Set to true to skip the count query on list operations. When set, meta.pagination.estimated_total returns -1 instead of an exact count.</summary>
    public string? SkipCount { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.Add("after", After);
        builder.Add("per_page", PerPage);
    }

    /// <inheritdoc />
    protected override void ApplyHeadersCore(HttpRequestMessage request)
    {
        if (!string.IsNullOrEmpty(SkipCount)) request.Headers.TryAddWithoutValidation("Skip-Count", SkipCount);
    }
}
