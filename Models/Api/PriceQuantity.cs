namespace PaddleBilling.NET.Models;

/// <summary>PriceQuantity.</summary>
public sealed class PriceQuantity
{
    /// <summary>Minimum quantity of the product related to this price that can be bought. Required if maximum set.</summary>
    public int? Minimum { get; set; }

    /// <summary>Maximum quantity of the product related to this price that can be bought. Required if minimum set. Must be greater than or equal to the minimum value.</summary>
    public int? Maximum { get; set; }
}
