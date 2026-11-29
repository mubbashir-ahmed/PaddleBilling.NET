namespace PaddleBilling.NET.Models;

/// <summary>Entity when working with a checkouts report.</summary>
public sealed class ReportCheckoutsModel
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
    public ReportTypeCheckouts? Type { get; set; }

    /// <summary>Filter criteria for this report. If no gte filter for checkout_created_at is passed, reports are filtered to include checkouts created in the last month. This means checkout_created_at is greater than or equal to (gte) the same date and time one calendar month before the report was generated, so the window is between 28 and 31 days depending on the month. To filter by a specific date range, pass two checkout_created_at filters with gte and lt operators.</summary>
    public IReadOnlyList<ReportCheckoutsModelFiltersItem>? Filters { get; set; }
}
