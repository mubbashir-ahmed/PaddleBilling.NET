using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportTypeCheckouts>))]
public enum ReportTypeCheckouts
{
    /// <summary>Checkouts reports contain information about your checkouts, including conversion and recovery data for each checkout session.</summary>
    [JsonStringEnumMemberName("checkouts")]
    Checkouts,
}
