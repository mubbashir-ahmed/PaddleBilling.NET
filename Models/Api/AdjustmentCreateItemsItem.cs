namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="AdjustmentCreate.Items"/>.</summary>
public sealed class AdjustmentCreateItemsItem
{
    /// <summary>Paddle ID for the transaction item that this adjustment item relates to, prefixed with txnitm_.</summary>
    public required string ItemId { get; set; }

    /// <summary>Type of adjustment for this transaction item. tax adjustments are automatically created by Paddle. Include amount when creating a partial adjustment.</summary>
    public required AdjustmentItemType Type { get; set; }

    /// <summary>Amount adjusted for this transaction item. Required when item type is partial.</summary>
    public string? Amount { get; set; }
}
