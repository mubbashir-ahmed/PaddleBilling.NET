using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether the subscription change results in a prorated credit or a charge.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<UpdateSummaryResultAction>))]
public enum UpdateSummaryResultAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Changes to the subscription results in a prorated credit.</summary>
    [JsonStringEnumMemberName("credit")]
    Credit,

    /// <summary>Changes to the subscription results in a prorated charge.</summary>
    [JsonStringEnumMemberName("charge")]
    Charge,
}
