using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>List of filters applied to this report.</summary>
public sealed class ReportPayoutReconciliationCreateModelFiltersItem
{
    /// <summary>Field name to filter by.</summary>
    public ReportFilterReconciliationName? Name { get; set; }

    /// <summary>Operator to use when filtering.</summary>
    public Operator? Operator { get; set; }

    /// <summary>Value to filter by. Check the allowed values descriptions for the name field to see valid values for a field.</summary>
    public JsonElement? Value { get; set; }
}
