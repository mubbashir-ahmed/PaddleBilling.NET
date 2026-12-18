namespace PaddleBilling.NET.Models;

/// <summary>Entity when working with a reconciliation report.</summary>
public sealed class ReportPayoutReconciliationCreateModel : ReportCreate
{
    /// <summary>Type of report to create.</summary>
    public ReportTypePayoutReconciliation Type { get; set; } = ReportTypePayoutReconciliation.PayoutReconciliation;

    /// <summary>Filter criteria for this report. If none of a gte filter for transaction_updated_at, a remittance_reference filter, or a balance_movement_date filter is passed, reports are filtered to include data updated in the last month. This means transaction_updated_at is greater than or equal to (gte) the same date and time one calendar month before the report was generated, so the window is between 28 and 31 days depending on the month.</summary>
    public IReadOnlyList<ReportPayoutReconciliationCreateModelFiltersItem>? Filters { get; set; }
}
