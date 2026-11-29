using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Settings to update for an individual payment method at checkout.</summary>
public sealed class CheckoutPaymentMethodSettingUpdate
{
    /// <summary>Whether this payment method is enabled for checkout.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<bool>? Enabled { get; set; }
}
