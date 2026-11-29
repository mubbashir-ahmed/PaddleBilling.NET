namespace PaddleBilling.NET.Models;

/// <summary>Duration.</summary>
public sealed class Duration
{
    /// <summary>Unit of time.</summary>
    public DurationInterval? Interval { get; set; }

    /// <summary>Amount of time.</summary>
    public int? Frequency { get; set; }
}
