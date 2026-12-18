namespace PaddleBilling.NET.Models;

/// <summary>Breakdown of the total for an adjustment item.</summary>
public sealed class AdjustmentItemTotals
{
    /// <summary>Amount multiplied by quantity.</summary>
    public string? Subtotal { get; set; }

    /// <summary>Total tax on the subtotal.</summary>
    public string? Tax { get; set; }

    /// <summary>Total after tax.</summary>
    public string? Total { get; set; }
}
