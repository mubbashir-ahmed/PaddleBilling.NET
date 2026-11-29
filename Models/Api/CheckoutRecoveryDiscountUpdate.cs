using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Discount to offer in a checkout recovery email.</summary>
public sealed class CheckoutRecoveryDiscountUpdate
{
    /// <summary>Kind of discount. percentage is the only kind.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutRecoveryDiscountType>? Type { get; set; }

    /// <summary>Percentage taken off the transaction total, as a string containing a whole number from 1 to 100. '10' means 10%.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<string>? Amount { get; set; }
}
