using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Field name to filter by.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportFilterReconciliationName>))]
public enum ReportFilterReconciliationName
{
    /// <summary>Filter by remittance reference. Pass an array with one string containing a remittance reference.</summary>
    [JsonStringEnumMemberName("remittance_reference")]
    RemittanceReference,

    /// <summary>Filter by transaction updated date. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("transaction_updated_at")]
    TransactionUpdatedAt,

    /// <summary>Filter by the date the balance movement occurred. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("balance_movement_date")]
    BalanceMovementDate,

    /// <summary>Filter by balance movement type. Pass one or more values from the BalanceMovementType enum.</summary>
    [JsonStringEnumMemberName("balance_movement_type")]
    BalanceMovementType,
}
