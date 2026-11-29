using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportTypePayoutReconciliation>))]
public enum ReportTypePayoutReconciliation
{
    /// <summary>Payout reconciliation reports contain information about your payout activity, including all transactions and adjustments that make up specific payouts.</summary>
    [JsonStringEnumMemberName("payout_reconciliation")]
    PayoutReconciliation,
}
