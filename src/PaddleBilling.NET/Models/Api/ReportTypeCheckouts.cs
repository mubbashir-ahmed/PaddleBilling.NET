using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportTypeCheckouts>))]
public enum ReportTypeCheckouts
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Checkouts reports contain information about your checkouts, including conversion and recovery data for each checkout session.</summary>
    [JsonStringEnumMemberName("checkouts")]
    Checkouts,
}
