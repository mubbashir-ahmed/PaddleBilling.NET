namespace PaddleBilling.NET.Models;

/// <summary>Represents the checkout feature settings for your account.</summary>
public sealed class CheckoutFeatures
{
    /// <summary>Whether customers can enter discount codes at checkout.</summary>
    public bool? DiscountsEnabled { get; set; }

    /// <summary>Whether the marketing consent checkbox is shown at checkout.</summary>
    public AudienceOptIn? AudienceOptIn { get; set; }

    /// <summary>Whether customers can save payment methods at checkout for future purchases.</summary>
    public bool? SavedPaymentMethodsEnabled { get; set; }
}
