namespace PaddleBilling.NET.Models;

/// <summary>An item in <see cref="TransactionPricingPreviewRequest.Items"/>.</summary>
public sealed class TransactionPricingPreviewRequestItemsItem
{
    /// <summary>Paddle ID for the price to add to this transaction, prefixed with pri_.</summary>
    public string? PriceId { get; set; }

    /// <summary>Quantity of the item to preview.</summary>
    public required int Quantity { get; set; }
}
