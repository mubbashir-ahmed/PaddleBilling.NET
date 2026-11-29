using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Filter criteria for this report. If no gte filter for updated_at is passed when creating, reports are filtered to include data updated in the last month. This means updated_at is greater than or equal to (gte) the same date and time one calendar month before the report was generated, so the window is between 28 and 31 days depending on the month.</summary>
public sealed class ReportAdjustmentsCreateModelFiltersItem
{
    /// <summary>Field name to filter by.</summary>
    public ReportFilterAdjustmentsName? Name { get; set; }

    /// <summary>Operator to use when filtering.</summary>
    public Operator? Operator { get; set; }

    /// <summary>Value to filter by. Check the allowed values descriptions for the name field to see valid values for a field.</summary>
    public JsonElement? Value { get; set; }
}
