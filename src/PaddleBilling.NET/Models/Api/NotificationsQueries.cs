using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /notifications</c>.</summary>
/// <remarks>
/// <para><see cref="PaddleBillingListQuery.OrderBy"/>: Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: id.</para>
/// <para><see cref="PaddleBillingListQuery.PerPage"/>: Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</para>
/// </remarks>
public sealed class ListNotificationsQuery : PaddleBillingListQuery
{
    /// <summary>Return entities related to the specified notification destination. Use a comma-separated list to specify multiple notification destination IDs.</summary>
    public IReadOnlyList<string>? NotificationSettingId { get; set; }

    /// <summary>Return entities that match a search query. Searches id and type fields.</summary>
    public string? Search { get; set; }

    /// <summary>Return entities that match the specified status. Use a comma-separated list to specify multiple status values.</summary>
    public IReadOnlyList<NotificationStatusQuery>? Status { get; set; }

    /// <summary>Return entities that contain the value specified. Pass a Paddle ID or email address that appears in the event payload, or part of one. Complete Paddle IDs and email addresses match exactly; partial values match as a prefix or substring, and must be at least three characters.</summary>
    public string? Filter { get; set; }

    /// <summary>Return entities up to a specific time. Pass an RFC 3339 datetime string.</summary>
    public string? To { get; set; }

    /// <summary>Return entities from a specific time. Pass an RFC 3339 datetime string.</summary>
    public string? From { get; set; }

    /// <inheritdoc />
    protected override void WriteFilters(QueryStringBuilder builder)
    {
        builder.AddList("notification_setting_id", NotificationSettingId);
        builder.Add("search", Search);
        builder.AddEnumList("status", Status);
        builder.Add("filter", Filter);
        builder.Add("to", To);
        builder.Add("from", From);
    }
}
