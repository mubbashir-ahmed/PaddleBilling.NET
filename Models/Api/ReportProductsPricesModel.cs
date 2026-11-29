namespace PaddleBilling.NET.Models;

/// <summary>Entity when working with a products and prices report.</summary>
public sealed class ReportProductsPricesModel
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
    public ReportTypeProductsPrices? Type { get; set; }

    /// <summary>Filter criteria for this report. product_updated_at and price_updated_at are defaulted independently: a field with no gte filter is filtered to include data updated in the last month, even when the other field has one. This means the field is set to greater than or equal to (gte) the same date and time one calendar month before the report was generated, so the window is between 28 and 31 days depending on the month.</summary>
    public IReadOnlyList<ReportProductsPricesModelFiltersItem>? Filters { get; set; }
}
