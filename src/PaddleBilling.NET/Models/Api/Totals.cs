namespace PaddleBilling.NET.Models;

/// <summary>Breakdown of a charge in the lowest denomination of a currency (e.g. cents for USD).</summary>
public sealed class Totals
{
    /// <summary>Subtotal before discount, tax, and deductions. If an item, unit price multiplied by quantity.</summary>
    public string? Subtotal { get; set; }

    /// <summary>Total discount as a result of any discounts applied. Except for percentage discounts, Paddle applies tax to discounts based on the line item price.tax_mode. If price.tax_mode for a line item is internal, Paddle removes tax from the discount applied.</summary>
    public string? Discount { get; set; }

    /// <summary>Total tax on the subtotal.</summary>
    public string? Tax { get; set; }

    /// <summary>Total after discount and tax.</summary>
    public string? Total { get; set; }
}
