namespace PaddleBilling.NET.Models;

/// <summary>Entity when working with reports for transaction or transaction line items.</summary>
public sealed class ReportTransactionsCreateModel : ReportCreate
{
    /// <summary>Type of report to create.</summary>
    public required ReportTypeTransactions Type { get; set; }

    /// <summary>Filter criteria for this report. If no gte filter for updated_at is passed, reports are filtered to include data updated in the last month. This means updated_at is greater than or equal to (gte) the same date and time one calendar month before the report was generated, so the window is between 28 and 31 days depending on the month.</summary>
    public IReadOnlyList<ReportTransactionsCreateModelFiltersItem>? Filters { get; set; }
}
