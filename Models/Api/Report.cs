namespace PaddleBilling.NET.Models;

/// <summary>A report entity. Every report type has the same shape; <see cref="Type"/> says which data it holds.</summary>
public sealed class Report
{
    /// <summary>Unique Paddle ID for this report, prefixed with rep_</summary>
    public string? Id { get; set; }

    /// <summary>Status of this report. Set automatically by Paddle. Reports are created as pending initially, then move to ready when they're available to download.</summary>
    public ReportStatus? Status { get; set; }

    /// <summary>Number of records in this report. null if the report is pending.</summary>
    public int? Rows { get; set; }

    /// <summary>RFC 3339 datetime string of when this report expires.</summary>
    public DateTimeOffset? ExpiresAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this report was last updated.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this report was created.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>Type of data in this report.</summary>
    public ReportType? Type { get; set; }

    /// <summary>Filter criteria for this report. If no gte filter for updated_at is passed, reports are filtered to include data updated in the last month. This means updated_at is greater than or equal to (gte) the same date and time one calendar month before the report was generated, so the window is between 28 and 31 days depending on the month.</summary>
    public IReadOnlyList<ReportFilter>? Filters { get; set; }
}
