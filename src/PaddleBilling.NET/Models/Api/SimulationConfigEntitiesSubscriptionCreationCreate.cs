using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Entities used to populate a subscription creation simulation: none, catalog items, or an existing transaction.</summary>
/// <remarks>Assign one of the derived types: <see cref="SimulationConfigEntitiesSubscriptionCreationNoPrices"/>, <see cref="SimulationConfigEntitiesSubscriptionCreationItems"/>, <see cref="SimulationConfigEntitiesSubscriptionCreationTransaction"/>. It is sent as the type you assign.</remarks>
[JsonDerivedType(typeof(SimulationConfigEntitiesSubscriptionCreationNoPrices))]
[JsonDerivedType(typeof(SimulationConfigEntitiesSubscriptionCreationItems))]
[JsonDerivedType(typeof(SimulationConfigEntitiesSubscriptionCreationTransaction))]
public abstract class SimulationConfigEntitiesSubscriptionCreationCreate
{
    private protected SimulationConfigEntitiesSubscriptionCreationCreate()
    {
    }
}
