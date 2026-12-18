namespace PaddleBilling.NET.Models;

/// <summary>Breakdown of how this adjustment affects your payout balance.</summary>
public sealed class AdjustmentPayoutTotals
{
    /// <summary>Adjustment total before tax and fees.</summary>
    public string? Subtotal { get; set; }

    /// <summary>Total tax on the adjustment subtotal.</summary>
    public string? Tax { get; set; }

    /// <summary>Adjustment total after tax.</summary>
    public string? Total { get; set; }

    /// <summary>Adjusted Paddle fee.</summary>
    public string? Fee { get; set; }

    /// <summary>Paddle fees retained for this adjustment.</summary>
    public string? RetainedFee { get; set; }

    /// <summary>Chargeback fees incurred for this adjustment. Only returned when the adjustment action is chargeback or chargeback_warning.</summary>
    public AdjustmentPayoutTotalsChargebackFee? ChargebackFee { get; set; }

    /// <summary>Adjusted payout earnings. This is the adjustment total plus adjusted fees.</summary>
    public string? Earnings { get; set; }

    /// <summary>Three-letter ISO 4217 currency code used for the payout for this transaction. If your primary currency has changed, this reflects the primary currency at the time the transaction was billed.</summary>
    public CurrencyCodePayout? CurrencyCode { get; set; }
}
