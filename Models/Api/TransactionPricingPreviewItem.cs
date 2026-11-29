namespace PaddleBilling.NET.Models;

/// <summary>TransactionPricingPreviewItem.</summary>
public sealed class TransactionPricingPreviewItem
{
    /// <summary>Paddle ID for the price to add to this transaction, prefixed with pri_.</summary>
    public string? PriceId { get; set; }

    /// <summary>Quantity of the item to preview.</summary>
    public int? Quantity { get; set; }
}
