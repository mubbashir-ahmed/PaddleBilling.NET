using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Scenario configuration. Each derived type configures one scenario.</summary>
/// <remarks>Assign one of the derived types: <see cref="SimulationConfigSubscriptionCancellationCreate"/>, <see cref="SimulationConfigSubscriptionCreationCreate"/>, <see cref="SimulationConfigSubscriptionPauseCreate"/>, <see cref="SimulationConfigSubscriptionRenewalCreate"/>, <see cref="SimulationConfigSubscriptionResumeCreate"/>. It is sent as the type you assign.</remarks>
[JsonDerivedType(typeof(SimulationConfigSubscriptionCancellationCreate))]
[JsonDerivedType(typeof(SimulationConfigSubscriptionCreationCreate))]
[JsonDerivedType(typeof(SimulationConfigSubscriptionPauseCreate))]
[JsonDerivedType(typeof(SimulationConfigSubscriptionRenewalCreate))]
[JsonDerivedType(typeof(SimulationConfigSubscriptionResumeCreate))]
public abstract class SimulationScenarioCreateConfig
{
    private protected SimulationScenarioCreateConfig()
    {
    }
}
