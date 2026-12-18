using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Status of a payout.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<PayoutStatus>))]
public enum PayoutStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Payout is created but not yet paid.</summary>
    [JsonStringEnumMemberName("unpaid")]
    Unpaid,

    /// <summary>Payout is paid.</summary>
    [JsonStringEnumMemberName("paid")]
    Paid,
}
