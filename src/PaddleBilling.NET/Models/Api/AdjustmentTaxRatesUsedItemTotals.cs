namespace PaddleBilling.NET.Models;

/// <summary>Calculated totals for the tax applied to this adjustment.</summary>
public sealed class AdjustmentTaxRatesUsedItemTotals
{
    /// <summary>Total before tax. For tax adjustments, the value is 0.</summary>
    public string? Subtotal { get; set; }

    /// <summary>Total tax on the subtotal.</summary>
    public string? Tax { get; set; }

    /// <summary>Total after tax.</summary>
    public string? Total { get; set; }
}
