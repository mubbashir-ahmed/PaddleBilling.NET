using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Payment method to verify. Currently only apple_pay is supported.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CheckoutDomainPaymentMethod>))]
public enum CheckoutDomainPaymentMethod
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Verify this checkout domain for Apple Pay.</summary>
    [JsonStringEnumMemberName("apple_pay")]
    ApplePay,
}
