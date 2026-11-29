namespace PaddleBilling.NET.Models;

/// <summary>Details of any chargeback fees incurred for this transaction.</summary>
public sealed class TransactionPayoutTotalsAdjustedChargebackFee
{
    /// <summary>Chargeback fee converted into the payout currency.</summary>
    public string? Amount { get; set; }

    /// <summary>Chargeback fee before conversion to the payout currency. null when the chargeback fee is the same as the payout currency.</summary>
    public TransactionPayoutTotalsAdjustedChargebackFeeOriginal? Original { get; set; }
}
