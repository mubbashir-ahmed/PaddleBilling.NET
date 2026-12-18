using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Why a saved payment method was deleted.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<PaymentMethodDeletionReason>))]
public enum PaymentMethodDeletionReason
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>A newer version of this payment method replaced it.</summary>
    [JsonStringEnumMemberName("replaced_by_newer_version")]
    ReplacedByNewerVersion,

    /// <summary>Deleted using the API.</summary>
    [JsonStringEnumMemberName("api")]
    Api,
}
