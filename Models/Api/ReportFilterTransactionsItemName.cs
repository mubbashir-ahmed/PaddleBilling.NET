using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Field name to filter by.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportFilterTransactionsItemName>))]
public enum ReportFilterTransactionsItemName
{
    /// <summary>Filter by collection mode. Pass an array of strings containing any valid value for the collection_mode field against a transaction.</summary>
    [JsonStringEnumMemberName("collection_mode")]
    CollectionMode,

    /// <summary>Filter by transaction or adjustment currency. Pass an array of strings containing any valid supported three-letter ISO 4217 currency code.</summary>
    [JsonStringEnumMemberName("currency_code")]
    CurrencyCode,

    /// <summary>Filter by transaction origin. Pass an array of strings containing any valid value for the origin field against a transaction.</summary>
    [JsonStringEnumMemberName("origin")]
    Origin,

    /// <summary>Filter by transaction or adjustment status. Pass an array of strings containing any valid value for the status field against a transaction or an adjustment.</summary>
    [JsonStringEnumMemberName("status")]
    Status,

    /// <summary>Filter by transaction or adjustment updated date. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("updated_at")]
    UpdatedAt,
}
