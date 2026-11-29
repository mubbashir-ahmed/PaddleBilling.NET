namespace PaddleBilling.NET.Models;

/// <summary>Single event simulations play a single event.</summary>
public sealed class SimulationRunSingleEventIncludesModel
{
    /// <summary>Unique Paddle ID for this simulation run, prefixed with ntfsimrun_.</summary>
    public string? Id { get; set; }

    /// <summary>Status of this simulation run.</summary>
    public SimulationRunStatus? Status { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Single event sent for this simulation, in the format entity.event_type.</summary>
    public EventTypeName? Type { get; set; }

    /// <summary>Events associated with this simulation run. Paddle creates a list of events for each simulation runs. Returned when the include parameter is used with the events value.</summary>
    public IReadOnlyList<SimulationRunSingleEventIncludesModelEventsItem>? Events { get; set; }
}
