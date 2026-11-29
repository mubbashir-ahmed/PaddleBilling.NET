namespace PaddleBilling.NET.Models;

/// <summary>Calculated totals for a price preview, including discounts, tax, and currency conversion.</summary>
public sealed class TransactionPricingPreviewDetails
{
    /// <summary>line_items</summary>
    public IReadOnlyList<TransactionPricingPreviewDetailsLineItemsItem>? LineItems { get; set; }
}
