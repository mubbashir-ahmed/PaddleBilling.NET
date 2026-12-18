namespace PaddleBilling.NET.Models;

/// <summary>Array of discounts applied to this preview line item. Empty if no discounts applied.</summary>
public sealed class TransactionPricingPreviewDetailsLineItemsItemDiscountsItem
{
    /// <summary>Related discount entity for this preview line item.</summary>
    public Discount? Discount { get; set; }

    /// <summary>Total amount discounted as a result of this discount.</summary>
    public string? Total { get; set; }

    /// <summary>Total amount discounted as a result of this discount in the format of a given currency. '</summary>
    public string? FormattedTotal { get; set; }
}
