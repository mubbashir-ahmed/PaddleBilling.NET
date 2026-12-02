namespace PaddleBilling.NET.Models;

/// <summary>Value of <see cref="AdjustmentPayoutTotalsChargebackFee.Original"/>.</summary>
public sealed class AdjustmentPayoutTotalsChargebackFeeOriginal
{
    /// <summary>Fee amount for this chargeback in the original currency.</summary>
    public string? Amount { get; set; }

    /// <summary>Three-letter ISO 4217 currency code for the original chargeback fee.</summary>
    public CurrencyCodeChargeback? CurrencyCode { get; set; }
}
