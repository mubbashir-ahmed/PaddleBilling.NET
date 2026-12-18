namespace PaddleBilling.NET.Models;

/// <summary>A length of time, as an interval and a frequency. Used for billing cycles and payment terms.</summary>
public sealed class Duration
{
    /// <summary>Unit of time.</summary>
    public DurationInterval? Interval { get; set; }

    /// <summary>Amount of time.</summary>
    public int? Frequency { get; set; }
}
