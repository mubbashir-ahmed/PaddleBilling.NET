using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportTypeBalance>))]
public enum ReportTypeBalance
{
    /// <summary>Balance reports contain information about your account balance activity, including all movements of funds in and out of your balance. Deprecated.</summary>
    [JsonStringEnumMemberName("balance")]
    Balance,
}
