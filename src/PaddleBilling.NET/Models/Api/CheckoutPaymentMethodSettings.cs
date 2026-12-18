namespace PaddleBilling.NET.Models;

/// <summary>Represents the checkout payment method settings for your account.</summary>
public sealed class CheckoutPaymentMethodSettings
{
    /// <summary>Settings for each payment method available at checkout, keyed by payment method. Every supported payment method is always present.</summary>
    public CheckoutPaymentMethods? PaymentMethods { get; set; }
}
