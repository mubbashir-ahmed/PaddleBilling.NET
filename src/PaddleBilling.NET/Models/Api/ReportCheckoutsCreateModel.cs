namespace PaddleBilling.NET.Models;

/// <summary>Entity when working with a checkouts report.</summary>
public sealed class ReportCheckoutsCreateModel : ReportCreate
{
    /// <summary>Type of report to create.</summary>
    public ReportTypeCheckouts Type { get; set; } = ReportTypeCheckouts.Checkouts;

    /// <summary>Filter criteria for this report. If no gte filter for checkout_created_at is passed, reports are filtered to include checkouts created in the last month. This means checkout_created_at is greater than or equal to (gte) the same date and time one calendar month before the report was generated, so the window is between 28 and 31 days depending on the month. To filter by a specific date range, pass two checkout_created_at filters with gte and lt operators.</summary>
    public IReadOnlyList<ReportCheckoutsCreateModelFiltersItem>? Filters { get; set; }
}
