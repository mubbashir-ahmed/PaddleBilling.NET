using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Kind of discount offered in a checkout recovery email.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CheckoutRecoveryDiscountType>))]
public enum CheckoutRecoveryDiscountType
{
    /// <summary>Discount is a percentage of the transaction total.</summary>
    [JsonStringEnumMemberName("percentage")]
    Percentage,
}
