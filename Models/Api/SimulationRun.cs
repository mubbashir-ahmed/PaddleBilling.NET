namespace PaddleBilling.NET.Models;

/// <summary>A run of a <see cref="Simulation"/>.</summary>
public sealed class SimulationRun
{
    /// <summary>Unique Paddle ID for this simulation run, prefixed with ntfsimrun_.</summary>
    public string? Id { get; set; }

    /// <summary>Status of this simulation run.</summary>
    public SimulationRunStatus? Status { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was created. Set automatically by Paddle.</summary>
    public DateTimeOffset? CreatedAt { get; set; }

    /// <summary>RFC 3339 datetime string of when this entity was updated. Set automatically by Paddle.</summary>
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>
    /// What the simulation sends: an event type such as <c>subscription.created</c>, or a scenario such as
    /// <c>subscription_creation</c>. Same values as <see cref="Simulation.Type"/>.
    /// </summary>
    public string? Type { get; set; }

    /// <summary>Events Paddle created for this run. Returned only when the include parameter has the events value.</summary>
    public IReadOnlyList<SimulationEvent>? Events { get; set; }
}
