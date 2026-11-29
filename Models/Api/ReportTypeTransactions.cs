using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportTypeTransactions>))]
public enum ReportTypeTransactions
{
    /// <summary>Transactions reports contain information about revenue received, past due invoices, draft and issued invoices, and canceled transactions.</summary>
    [JsonStringEnumMemberName("transactions")]
    Transactions,

    /// <summary>Transactions reports contain information about revenue received, past due invoices, draft and issued invoices, and canceled transactions. The report is broken down by line item level.</summary>
    [JsonStringEnumMemberName("transaction_line_items")]
    TransactionLineItems,
}
