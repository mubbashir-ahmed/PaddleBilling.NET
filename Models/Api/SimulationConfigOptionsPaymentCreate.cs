using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Payment outcome to simulate for a renewal or resume scenario.</summary>
/// <remarks>Assign one of the derived types: <see cref="SimulationConfigOptionsPaymentSuccess"/>, <see cref="SimulationConfigOptionsPaymentFailed"/>, <see cref="SimulationConfigOptionsPaymentRecoveredExisting"/>, <see cref="SimulationConfigOptionsPaymentRecoveredUpdated"/>. It is sent as the type you assign.</remarks>
[JsonDerivedType(typeof(SimulationConfigOptionsPaymentSuccess))]
[JsonDerivedType(typeof(SimulationConfigOptionsPaymentFailed))]
[JsonDerivedType(typeof(SimulationConfigOptionsPaymentRecoveredExisting))]
[JsonDerivedType(typeof(SimulationConfigOptionsPaymentRecoveredUpdated))]
public abstract class SimulationConfigOptionsPaymentCreate
{
    private protected SimulationConfigOptionsPaymentCreate()
    {
    }
}
