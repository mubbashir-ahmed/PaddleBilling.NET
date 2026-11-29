namespace PaddleBilling.NET.Models;

/// <summary>Represents the checkout recovery settings for your account.</summary>
public sealed class CheckoutRecovery
{
    /// <summary>Whether Paddle emails customers who abandon a checkout.</summary>
    public bool? Enabled { get; set; }

    /// <summary>Discount offered in a checkout recovery email.</summary>
    public CheckoutRecoveryDiscount? Discount { get; set; }
}
