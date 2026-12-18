namespace PaddleBilling.NET.Models;

/// <summary>Entity when working with a subscriptions report.</summary>
public sealed class ReportSubscriptionsCreateModel : ReportCreate
{
    /// <summary>Type of report to create.</summary>
    public ReportTypeSubscriptions Type { get; set; } = ReportTypeSubscriptions.Subscriptions;

    /// <summary>Filter criteria for this report. Subscriptions reports have no default date range. If you don't pass a subscription_created_at filter, reports include all your subscriptions. To filter by a specific date range, pass two subscription_created_at filters with gte and lt operators.</summary>
    public IReadOnlyList<ReportSubscriptionsCreateModelFiltersItem>? Filters { get; set; }
}
