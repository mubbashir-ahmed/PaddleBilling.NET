namespace PaddleBilling.NET.Models;

/// <summary>The metric's time axis and the bucketing it allows when querying.</summary>
public sealed class MetricEntityTimeDimension
{
    /// <summary>Allowed grouping intervals for the metric's time dimension.</summary>
    public IReadOnlyList<MetricEntityTimeDimensionIntervalsItem>? Intervals { get; set; }

    /// <summary>Maximum supported look-back window, in days, when querying this metric.</summary>
    public int? MaxLookbackDays { get; set; }
}
