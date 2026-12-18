namespace PaddleBilling.NET.Models;

/// <summary>Value of <see cref="AdjustmentPayoutTotals.ChargebackFee"/>.</summary>
public sealed class AdjustmentPayoutTotalsChargebackFee
{
    /// <summary>Chargeback fee converted into the payout currency.</summary>
    public string? Amount { get; set; }

    /// <summary>Chargeback fee before conversion to the payout currency. null when the chargeback fee is the same as the payout currency.</summary>
    public AdjustmentPayoutTotalsChargebackFeeOriginal? Original { get; set; }
}
