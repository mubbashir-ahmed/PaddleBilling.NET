using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /notification-settings</c>.</summary>
/// <remarks>
/// <para><see cref="PaddleBillingListQuery.OrderBy"/>: Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: id.</para>
/// <para><see cref="PaddleBillingListQuery.PerPage"/>: Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 200; Maximum: 200.</para>
/// </remarks>
public sealed class ListNotificationSettingsQuery : PaddleBillingListQuery
{
    /// <summary>Determine whether returned entities are active (true) or not (false).</summary>
    public bool? Active { get; set; }

    /// <summary>Return entities that match the specified traffic source.</summary>
    public NotificationSettingTrafficSource? TrafficSource { get; set; }

    /// <inheritdoc />
    protected override void WriteFilters(QueryStringBuilder builder)
    {
        builder.Add("active", Active);
        builder.AddEnum("traffic_source", TrafficSource);
    }
}
