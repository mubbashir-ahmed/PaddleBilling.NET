using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Whether the subscription change results in a prorated credit or a charge.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<UpdateSummaryResultAction>))]
public enum UpdateSummaryResultAction
{
    /// <summary>Changes to the subscription results in a prorated credit.</summary>
    [JsonStringEnumMemberName("credit")]
    Credit,

    /// <summary>Changes to the subscription results in a prorated charge.</summary>
    [JsonStringEnumMemberName("charge")]
    Charge,
}
