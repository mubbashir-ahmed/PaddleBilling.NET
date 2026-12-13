namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="SimulationConfigEntitiesSubscriptionCreationItems.Items"/>.</summary>
public sealed class SimulationConfigEntitiesSubscriptionCreationItemsItemsItem
{
    /// <summary>Quantity to bill for.</summary>
    public required int Quantity { get; set; }

    /// <summary>Paddle ID of an an existing catalog price to bill for.</summary>
    public required string PriceId { get; set; }
}
