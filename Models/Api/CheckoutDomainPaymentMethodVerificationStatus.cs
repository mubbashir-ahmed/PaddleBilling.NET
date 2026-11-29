using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Payment method verification status for this checkout domain.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CheckoutDomainPaymentMethodVerificationStatus>))]
public enum CheckoutDomainPaymentMethodVerificationStatus
{
    /// <summary>Payment method is verified for this checkout domain.</summary>
    [JsonStringEnumMemberName("verified")]
    Verified,

    /// <summary>Payment method isn't verified for this checkout domain.</summary>
    [JsonStringEnumMemberName("unverified")]
    Unverified,
}
