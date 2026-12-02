namespace PaddleBilling.NET.Models;

/// <summary>A period of time with a start and an end, such as a billing period.</summary>
public sealed class TimePeriod
{
    /// <summary>RFC 3339 datetime string of when this period starts.</summary>
    public DateTimeOffset? StartsAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this period ends.</summary>
    public DateTimeOffset? EndsAt { get; set; }
}
