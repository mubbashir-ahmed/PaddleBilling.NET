namespace PaddleBilling.NET.Models;

/// <summary>Chargeback fee before conversion to the payout currency. null when the chargeback fee is the same as the payout currency.</summary>
public sealed class TransactionPayoutTotalsAdjustedChargebackFeeOriginal
{
    /// <summary>Fee amount for this chargeback in the original currency.</summary>
    public string? Amount { get; set; }

    /// <summary>Three-letter ISO 4217 currency code for the original chargeback fee.</summary>
    public CurrencyCodeChargeback? CurrencyCode { get; set; }
}
