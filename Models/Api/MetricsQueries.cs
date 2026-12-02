using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /metrics/explore/entities</c>.</summary>
public sealed class ListExploreMetricEntitiesQuery : PaddleBillingQuery
{
    /// <summary>Return the metric that matches the specified entity name. Omit to return all metrics that are available. An unknown value, including subscriptions in sandbox, returns unknown_entity.</summary>
    public MetricEntity? Entity { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddEnum("entity", Entity);
    }
}

/// <summary>Query parameters for <c>POST /metrics/explore</c>.</summary>
public sealed class RunExploreMetricsQueryQuery : PaddleBillingQuery, ICursorQuery
{
    /// <summary>Pagination cursor from the previous response's meta.pagination.next. Omit for the first page. Send the same request body with it: a cursor that doesn't match the body you send is rejected with invalid_cursor.</summary>
    public string? After { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.Add("after", After);
    }
}

/// <summary>Query parameters for <c>GET /metrics/monthly-recurring-revenue</c>.</summary>
public sealed class GetMetricsMonthlyRecurringRevenueQuery : PaddleBillingQuery
{
    /// <summary>Return data from a specific date. Pass an RFC 3339 full-date string. Interpreted at 00:00 UTC. Must be before or the same as to.</summary>
    public string? From { get; set; }

    /// <summary>Return data up to a specific date. Pass an RFC 3339 full-date string. Interpreted as 00:00 UTC. Must be after or the same as from.</summary>
    public string? To { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.Add("from", From);
        builder.Add("to", To);
    }
}

/// <summary>Query parameters for <c>GET /metrics/active-subscribers</c>.</summary>
public sealed class GetMetricsActiveSubscribersQuery : PaddleBillingQuery
{
    /// <summary>Return data from a specific date. Pass an RFC 3339 full-date string. Interpreted at 00:00 UTC. Must be before or the same as to.</summary>
    public string? From { get; set; }

    /// <summary>Return data up to a specific date. Pass an RFC 3339 full-date string. Interpreted as 00:00 UTC. Must be after or the same as from.</summary>
    public string? To { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.Add("from", From);
        builder.Add("to", To);
    }
}

/// <summary>Query parameters for <c>GET /metrics/monthly-recurring-revenue-change</c>.</summary>
public sealed class GetMetricsMonthlyRecurringRevenueChangeQuery : PaddleBillingQuery
{
    /// <summary>Return data from a specific date. Pass an RFC 3339 full-date string. Interpreted at 00:00 UTC. Must be before or the same as to.</summary>
    public string? From { get; set; }

    /// <summary>Return data up to a specific date. Pass an RFC 3339 full-date string. Interpreted as 00:00 UTC. Must be after or the same as from.</summary>
    public string? To { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.Add("from", From);
        builder.Add("to", To);
    }
}

/// <summary>Query parameters for <c>GET /metrics/revenue</c>.</summary>
public sealed class GetMetricsRevenueQuery : PaddleBillingQuery
{
    /// <summary>Return data from a specific date. Pass an RFC 3339 full-date string. Interpreted at 00:00 UTC. Must be before or the same as to.</summary>
    public string? From { get; set; }

    /// <summary>Return data up to a specific date. Pass an RFC 3339 full-date string. Interpreted as 00:00 UTC. Must be after or the same as from.</summary>
    public string? To { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.Add("from", From);
        builder.Add("to", To);
    }
}

/// <summary>Query parameters for <c>GET /metrics/refunds</c>.</summary>
public sealed class GetMetricsRefundsQuery : PaddleBillingQuery
{
    /// <summary>Return data from a specific date. Pass an RFC 3339 full-date string. Interpreted at 00:00 UTC. Must be before or the same as to.</summary>
    public string? From { get; set; }

    /// <summary>Return data up to a specific date. Pass an RFC 3339 full-date string. Interpreted as 00:00 UTC. Must be after or the same as from.</summary>
    public string? To { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.Add("from", From);
        builder.Add("to", To);
    }
}

/// <summary>Query parameters for <c>GET /metrics/chargebacks</c>.</summary>
public sealed class GetMetricsChargebacksQuery : PaddleBillingQuery
{
    /// <summary>Return data from a specific date. Pass an RFC 3339 full-date string. Interpreted at 00:00 UTC. Must be before or the same as to.</summary>
    public string? From { get; set; }

    /// <summary>Return data up to a specific date. Pass an RFC 3339 full-date string. Interpreted as 00:00 UTC. Must be after or the same as from.</summary>
    public string? To { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.Add("from", From);
        builder.Add("to", To);
    }
}

/// <summary>Query parameters for <c>GET /metrics/checkout-conversion</c>.</summary>
public sealed class GetMetricsCheckoutConversionQuery : PaddleBillingQuery
{
    /// <summary>Return data from a specific date. Pass an RFC 3339 full-date string. Interpreted at 00:00 UTC. Must be before or the same as to.</summary>
    public string? From { get; set; }

    /// <summary>Return data up to a specific date. Pass an RFC 3339 full-date string. Interpreted as 00:00 UTC. Must be after or the same as from.</summary>
    public string? To { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.Add("from", From);
        builder.Add("to", To);
    }
}
