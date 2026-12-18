using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportTypePayoutReconciliation>))]
public enum ReportTypePayoutReconciliation
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Payout reconciliation reports contain information about your payout activity, including all transactions and adjustments that make up specific payouts.</summary>
    [JsonStringEnumMemberName("payout_reconciliation")]
    PayoutReconciliation,
}
