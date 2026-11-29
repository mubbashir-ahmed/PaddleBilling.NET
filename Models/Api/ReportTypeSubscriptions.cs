using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ReportTypeSubscriptions>))]
public enum ReportTypeSubscriptions
{
    /// <summary>Subscriptions reports contain information about your subscriptions, including status, items, billing cycle, billing dates, and customer location. Reports contain the current state of each subscription.</summary>
    [JsonStringEnumMemberName("subscriptions")]
    Subscriptions,
}
