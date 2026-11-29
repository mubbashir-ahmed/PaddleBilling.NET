using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>ReportFilterAdjustmentsName.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportFilterAdjustmentsName>))]
public enum ReportFilterAdjustmentsName
{
    /// <summary>Filter by adjustment action. Pass an array of strings containing any valid value for the action field against an adjustment.</summary>
    [JsonStringEnumMemberName("action")]
    Action,

    /// <summary>Filter by transaction or adjustment currency. Pass an array of strings containing any valid supported three-letter ISO 4217 currency code.</summary>
    [JsonStringEnumMemberName("currency_code")]
    CurrencyCode,

    /// <summary>Filter by transaction or adjustment status. Pass an array of strings containing any valid value for the status field against a transaction or an adjustment.</summary>
    [JsonStringEnumMemberName("status")]
    Status,

    /// <summary>Filter by transaction or adjustment updated date. Pass an RFC 3339 datetime string.</summary>
    [JsonStringEnumMemberName("updated_at")]
    UpdatedAt,
}
