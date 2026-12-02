using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="ReportTransactionsCreateModel.Filters"/>.</summary>
public sealed class ReportTransactionsCreateModelFiltersItem
{
    /// <summary>Field name to filter by.</summary>
    public ReportFilterTransactionsItemName? Name { get; set; }

    /// <summary>Operator to use when filtering.</summary>
    public Operator? Operator { get; set; }

    /// <summary>Value to filter by. Check the allowed values descriptions for the name field to see valid values for a field.</summary>
    public ReportFilterValue? Value { get; set; }
}
