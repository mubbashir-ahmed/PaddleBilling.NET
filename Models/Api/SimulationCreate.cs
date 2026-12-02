using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>A simulation request: either a single event or a scenario.</summary>
/// <remarks>Assign one of the derived types: <see cref="SimulationStandardEventsCreate"/>, <see cref="SimulationScenarioEventsCreate"/>. It is sent as the type you assign.</remarks>
[JsonDerivedType(typeof(SimulationStandardEventsCreate))]
[JsonDerivedType(typeof(SimulationScenarioEventsCreate))]
public abstract class SimulationCreate
{
    private protected SimulationCreate()
    {
    }
}
