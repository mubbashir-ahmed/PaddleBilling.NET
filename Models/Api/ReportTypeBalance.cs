using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of report.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<ReportTypeBalance>))]
public enum ReportTypeBalance
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Balance reports contain information about your account balance activity, including all movements of funds in and out of your balance. Deprecated.</summary>
    [JsonStringEnumMemberName("balance")]
    Balance,
}
