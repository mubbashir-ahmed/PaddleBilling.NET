using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of balance movement to filter by.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<BalanceMovementType>))]
public enum BalanceMovementType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>A manual adjustment to your balance that isn't tied to a specific transaction.</summary>
    [JsonStringEnumMemberName("rebate")]
    Rebate,

    /// <summary>A SWIFT or wire-transfer fee deducted when your payout is made. It isn't tied to a specific transaction.</summary>
    [JsonStringEnumMemberName("swift_fee")]
    SwiftFee,

    /// <summary>Your earnings from a paid transaction. This is the most common balance movement.</summary>
    [JsonStringEnumMemberName("sale")]
    Sale,

    /// <summary>Refunds some or all the related transaction. Must be approved by Paddle in most cases.</summary>
    [JsonStringEnumMemberName("refund")]
    Refund,

    /// <summary>Warning of an upcoming chargeback for the related transaction. Automatically created by Paddle.</summary>
    [JsonStringEnumMemberName("chargeback_warning")]
    ChargebackWarning,

    /// <summary>Reversal of a chargeback warning for the related transaction. Automatically created by Paddle.</summary>
    [JsonStringEnumMemberName("chargeback_warning_reverse")]
    ChargebackWarningReverse,

    /// <summary>Chargeback for the related transaction. Automatically created by Paddle when a customer successfully disputes a charge.</summary>
    [JsonStringEnumMemberName("chargeback")]
    Chargeback,

    /// <summary>Reversal of a chargeback for the related transaction. Automatically created by Paddle when Paddle contests a chargeback successfully.</summary>
    [JsonStringEnumMemberName("chargeback_reverse")]
    ChargebackReverse,

    /// <summary>Credits some or all the related transaction.</summary>
    [JsonStringEnumMemberName("credit")]
    Credit,
}
