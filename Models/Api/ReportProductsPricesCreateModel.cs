namespace PaddleBilling.NET.Models;

/// <summary>Entity when working with a products and prices report.</summary>
public sealed class ReportProductsPricesCreateModel : ReportCreate
{
    /// <summary>Type of report to create.</summary>
    public ReportTypeProductsPrices Type { get; set; } = ReportTypeProductsPrices.ProductsPrices;

    /// <summary>Filter criteria for this report. product_updated_at and price_updated_at are defaulted independently: a field with no gte filter is filtered to include data updated in the last month, even when the other field has one. This means the field is set to greater than or equal to (gte) the same date and time one calendar month before the report was generated, so the window is between 28 and 31 days depending on the month.</summary>
    public IReadOnlyList<ReportProductsPricesCreateModelFiltersItem>? Filters { get; set; }
}
