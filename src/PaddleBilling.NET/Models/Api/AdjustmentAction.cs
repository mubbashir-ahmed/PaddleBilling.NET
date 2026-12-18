using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How this adjustment impacts the related transaction.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<AdjustmentAction>))]
public enum AdjustmentAction
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Credits some or all the related transaction.</summary>
    [JsonStringEnumMemberName("credit")]
    Credit,

    /// <summary>Refunds some or all the related transaction. Must be approved by Paddle in most cases.</summary>
    [JsonStringEnumMemberName("refund")]
    Refund,

    /// <summary>Chargeback for the related transaction. Automatically created by Paddle when a customer successfully disputes a charge.</summary>
    [JsonStringEnumMemberName("chargeback")]
    Chargeback,

    /// <summary>Reversal of a chargeback for the related transaction. Automatically created by Paddle when Paddle contests a chargeback successfully.</summary>
    [JsonStringEnumMemberName("chargeback_reverse")]
    ChargebackReverse,

    /// <summary>Warning of an upcoming chargeback for the related transaction. Automatically created by Paddle.</summary>
    [JsonStringEnumMemberName("chargeback_warning")]
    ChargebackWarning,

    /// <summary>Reversal of a chargeback warning for the related transaction. Automatically created by Paddle.</summary>
    [JsonStringEnumMemberName("chargeback_warning_reverse")]
    ChargebackWarningReverse,

    /// <summary>Reversal of a credit for the related transaction. Automatically created by Paddle.</summary>
    [JsonStringEnumMemberName("credit_reverse")]
    CreditReverse,
}
