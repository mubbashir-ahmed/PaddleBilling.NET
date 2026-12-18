namespace PaddleBilling.NET.Models;

/// <summary>Breakdown of the total for an adjustment.</summary>
public sealed class AdjustmentTotals
{
    /// <summary>Total before tax. For tax adjustments, the value is 0.</summary>
    public string? Subtotal { get; set; }

    /// <summary>Total tax on the subtotal.</summary>
    public string? Tax { get; set; }

    /// <summary>Total after tax.</summary>
    public string? Total { get; set; }

    /// <summary>Total fee taken by Paddle for this adjustment.</summary>
    public string? Fee { get; set; }

    /// <summary>Paddle fees retained for this adjustment.</summary>
    public string? RetainedFee { get; set; }

    /// <summary>Total earnings. This is the subtotal minus the fee. For tax adjustments, this value is negative, which means a positive effect in the transaction earnings. This is because the fee is originally calculated from the transaction total, so if a tax adjustment is made, then the fee portion of it is returned.</summary>
    public string? Earnings { get; set; }

    /// <summary>Three-letter ISO 4217 currency code used for this adjustment.</summary>
    public CurrencyCode? CurrencyCode { get; set; }
}
