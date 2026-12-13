namespace PaddleBilling.NET.Models;

/// <summary>Represents a request to verify a payment method for a checkout domain.</summary>
public sealed class CheckoutDomainVerifyPaymentMethod
{
    /// <summary>Payment method to verify. Currently only apple_pay is supported.</summary>
    public required CheckoutDomainPaymentMethod PaymentMethod { get; set; }
}
