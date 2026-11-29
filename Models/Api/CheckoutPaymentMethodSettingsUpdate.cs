using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents the checkout payment method settings for your account when updating them.</summary>
public sealed class CheckoutPaymentMethodSettingsUpdate
{
    /// <summary>Settings to update for each payment method, keyed by payment method. Send only the payment methods that you want to change.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodsUpdate>? PaymentMethods { get; set; }
}
