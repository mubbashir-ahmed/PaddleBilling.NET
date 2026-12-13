using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents a simulation entity for a scenario when creating.</summary>
public sealed class SimulationScenarioEventsCreate : SimulationCreate
{
    /// <summary>Paddle ID of the notification setting where this simulation is sent, prefixed with ntfset_.</summary>
    public required string NotificationSettingId { get; set; }

    /// <summary>Name of this simulation.</summary>
    public required string Name { get; set; }

    /// <summary>Scenario for this simulation. Scenario simulations play all events sent for a subscription lifecycle event.</summary>
    public required SimulationScenarioEventsType Type { get; set; }

    /// <summary>Configuration for this scenario simulation. Use to simulate more granular flows and populate payloads with your own entity data. If omitted, Paddle simulates the default scenario flow and populates payloads with demo examples.</summary>
    public SimulationScenarioCreateConfig? Config { get; set; }
}
