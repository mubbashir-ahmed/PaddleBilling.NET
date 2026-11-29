namespace PaddleBilling.NET.Models;

/// <summary>Breakdown of the payout total for a transaction after adjustments. null until the transaction is completed.</summary>
public sealed class TransactionPayoutTotalsAdjusted
{
    /// <summary>Total before tax and fees.</summary>
    public string? Subtotal { get; set; }

    /// <summary>Total tax on the subtotal.</summary>
    public string? Tax { get; set; }

    /// <summary>Total after tax.</summary>
    public string? Total { get; set; }

    /// <summary>Total fee taken by Paddle for this payout.</summary>
    public string? Fee { get; set; }

    /// <summary>Paddle fees retained for this adjustment.</summary>
    public string? RetainedFee { get; set; }

    /// <summary>Details of any chargeback fees incurred for this transaction.</summary>
    public TransactionPayoutTotalsAdjustedChargebackFee? ChargebackFee { get; set; }

    /// <summary>Total earnings for this payout. This is the subtotal minus the fee.</summary>
    public string? Earnings { get; set; }

    /// <summary>Three-letter ISO 4217 currency code used for the payout for this transaction. If your primary currency has changed, this reflects the primary currency at the time the transaction was billed.</summary>
    public CurrencyCodePayout? CurrencyCode { get; set; }

    /// <summary>Currency exchange rate, including margin if applicable. 1.0 if the transaction currency matches your payout currency.</summary>
    public string? ExchangeRate { get; set; }
}
