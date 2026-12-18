using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportTypeTransactions>))]
public enum ReportTypeTransactions
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Transactions reports contain information about revenue received, past due invoices, draft and issued invoices, and canceled transactions.</summary>
    [JsonStringEnumMemberName("transactions")]
    Transactions,

    /// <summary>Transactions reports contain information about revenue received, past due invoices, draft and issued invoices, and canceled transactions. The report is broken down by line item level.</summary>
    [JsonStringEnumMemberName("transaction_line_items")]
    TransactionLineItems,
}
