using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>List of filters applied to this report.</summary>
public sealed class ReportProductsPricesCreateModelFiltersItem
{
    /// <summary>Field name to filter by.</summary>
    public ReportFilterProductsPricesName? Name { get; set; }

    /// <summary>Operator to use when filtering.</summary>
    public Operator? Operator { get; set; }

    /// <summary>Value to filter by.</summary>
    public JsonElement? Value { get; set; }
}
