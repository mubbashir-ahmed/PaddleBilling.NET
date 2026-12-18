namespace PaddleBilling.NET.Models;

/// <summary>A filter on a <see cref="Report"/>.</summary>
public sealed class ReportFilter
{
    /// <summary>Field name to filter by.</summary>
    public ReportFilterName? Name { get; set; }

    /// <summary>Operator to use when filtering. null means the value must match.</summary>
    public Operator? Operator { get; set; }

    /// <summary>Value to filter by. Check the allowed values descriptions for the name field to see valid values for a field.</summary>
    public ReportFilterValue? Value { get; set; }
}
