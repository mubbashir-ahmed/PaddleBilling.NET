using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Payment method to verify. Currently only apple_pay is supported.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CheckoutDomainPaymentMethod>))]
public enum CheckoutDomainPaymentMethod
{
    /// <summary>Verify this checkout domain for Apple Pay.</summary>
    [JsonStringEnumMemberName("apple_pay")]
    ApplePay,
}
