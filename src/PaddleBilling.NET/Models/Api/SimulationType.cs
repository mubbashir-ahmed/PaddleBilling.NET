namespace PaddleBilling.NET.Models;

/// <summary>Represents a simulation type.</summary>
public sealed class SimulationType
{
    /// <summary>Type of simulation sent by Paddle. Single event simulations are in the format entity.event_type; scenario simulations are in snake_case.</summary>
    public string? Name { get; set; }

    /// <summary>Descriptive label for this simulation type. Typically gives more context about a scenario. Single event simulations are in the format entity.event_type.</summary>
    public string? Label { get; set; }

    /// <summary>Short description of this simulation type.</summary>
    public string? Description { get; set; }

    /// <summary>Group for this simulation type. Typically the entity that this event relates to.</summary>
    public string? Group { get; set; }

    /// <summary>Type of simulation.</summary>
    public SimulationKind? Type { get; set; }

    /// <summary>List of events that will be sent for this simulation type.</summary>
    public IReadOnlyList<SimulationTypeEventsItem>? Events { get; set; }
}
