using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Represents the checkout feature settings for your account when updating them.</summary>
public sealed class CheckoutFeaturesUpdate
{
    /// <summary>Whether customers can enter discount codes at checkout.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<bool>? DiscountsEnabled { get; set; }

    /// <summary>Whether the marketing consent checkbox is shown at checkout.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<AudienceOptIn>? AudienceOptIn { get; set; }

    /// <summary>Whether customers can save payment methods at checkout for future purchases.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<bool>? SavedPaymentMethodsEnabled { get; set; }
}
