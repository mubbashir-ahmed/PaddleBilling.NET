namespace PaddleBilling.NET.Models;

/// <summary>Breakdown of all the adjustments made against a transaction in the transaction currency.</summary>
public sealed class TransactionAdjustmentsTotalsInclude
{
    /// <summary>Total before tax.</summary>
    public string? Subtotal { get; set; }

    /// <summary>Total tax on the subtotal.</summary>
    public string? Tax { get; set; }

    /// <summary>Total after tax.</summary>
    public string? Total { get; set; }

    /// <summary>Total fee taken by Paddle.</summary>
    public string? Fee { get; set; }

    /// <summary>Total gateway fee retained by Paddle.</summary>
    public string? RetainedFee { get; set; }

    /// <summary>Total earnings. This is the subtotal minus the fee. For tax adjustments, this value is negative, which means a positive effect in the transaction earnings. This is because the fee is originally calculated from the transaction total, so if a tax adjustment is made, then the fee portion of it is returned. As a result, the earnings from all the adjustments performed could be either negative, positive or zero.</summary>
    public string? Earnings { get; set; }

    /// <summary>Breakdown of the total adjustments by adjustment action.</summary>
    public TransactionAdjustmentsTotalsIncludeBreakdown? Breakdown { get; set; }

    /// <summary>Three-letter ISO 4217 currency code used for adjustments for this transaction.</summary>
    public CurrencyCode? CurrencyCode { get; set; }
}
