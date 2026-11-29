using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents the checkout recovery settings for your account when updating them.</summary>
public sealed class CheckoutRecoveryUpdate
{
    /// <summary>Whether Paddle emails customers who abandon a checkout.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<bool>? Enabled { get; set; }

    /// <summary>Discount to offer in a checkout recovery email.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutRecoveryDiscountUpdate>? Discount { get; set; }
}
