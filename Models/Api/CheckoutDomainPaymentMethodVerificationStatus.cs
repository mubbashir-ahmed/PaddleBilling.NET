using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Payment method verification status for this checkout domain.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CheckoutDomainPaymentMethodVerificationStatus>))]
public enum CheckoutDomainPaymentMethodVerificationStatus
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Payment method is verified for this checkout domain.</summary>
    [JsonStringEnumMemberName("verified")]
    Verified,

    /// <summary>Payment method isn't verified for this checkout domain.</summary>
    [JsonStringEnumMemberName("unverified")]
    Unverified,
}
