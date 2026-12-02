using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>A simulation update: either a single event or a scenario.</summary>
/// <remarks>Assign one of the derived types: <see cref="SimulationStandardEventsUpdate"/>, <see cref="SimulationScenarioEventsUpdate"/>. It is sent as the type you assign.</remarks>
[JsonDerivedType(typeof(SimulationStandardEventsUpdate))]
[JsonDerivedType(typeof(SimulationScenarioEventsUpdate))]
public abstract class SimulationUpdate
{
    private protected SimulationUpdate()
    {
    }
}
