namespace PaddleBilling.NET.Models.Requests;

/// <summary>
/// Comparison against a Paddle date-time query parameter.
/// </summary>
public sealed class DateTimeFilter
{
    /// <summary>Exact match. Written as <c>field=value</c>.</summary>
    public DateTimeOffset? EqualTo { get; set; }

    /// <summary>Less than. Written as <c>field[LT]</c>.</summary>
    public DateTimeOffset? Before { get; set; }

    /// <summary>Less than or equal. Written as <c>field[LTE]</c>.</summary>
    public DateTimeOffset? BeforeOrEqual { get; set; }

    /// <summary>Greater than. Written as <c>field[GT]</c>.</summary>
    public DateTimeOffset? After { get; set; }

    /// <summary>Greater than or equal. Written as <c>field[GTE]</c>.</summary>
    public DateTimeOffset? AfterOrEqual { get; set; }
}
