namespace PaddleBilling.NET.Models;

/// <summary>Entity when working with a subscriptions report.</summary>
public sealed class ReportSubscriptionsModel
{
    /// <summary>Unique Paddle ID for this report, prefixed with rep_</summary>
    public string? Id { get; set; }

    /// <summary>Status of this report. Set automatically by Paddle. Reports are created as pending initially, then move to ready when they're available to download.</summary>
    public ReportStatus? Status { get; set; }

    /// <summary>Number of records in this report. null if the report is pending.</summary>
    public int? Rows { get; set; }

    /// <summary>RFC 3339 datetime string.</summary>
    public DateTimeOffset? ExpiresAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this report was last updated.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this report was created.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>Type of report to create.</summary>
    public ReportTypeSubscriptions? Type { get; set; }

    /// <summary>Filter criteria for this report. Subscriptions reports have no default date range. If you don't pass a subscription_created_at filter, reports include all your subscriptions. To filter by a specific date range, pass two subscription_created_at filters with gte and lt operators.</summary>
    public IReadOnlyList<ReportSubscriptionsModelFiltersItem>? Filters { get; set; }
}
