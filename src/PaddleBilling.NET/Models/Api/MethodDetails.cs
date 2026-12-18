namespace PaddleBilling.NET.Models;

/// <summary>Information about the payment method used for a payment attempt.</summary>
public sealed class MethodDetails
{
    /// <summary>Type of payment method used for this payment attempt.</summary>
    public TransactionPaymentMethodType? Type { get; set; }

    /// <summary>Information about the underlying payment method used to pay. Populated for payment methods that offer multiple payment options, like korea_local. Deprecated - use top-level type objects instead.</summary>
    public UnderlyingDetails? UnderlyingDetails { get; set; }

    /// <summary>Information about the Korean credit or debit card used to pay.</summary>
    public SouthKoreaLocalCard? SouthKoreaLocalCard { get; set; }

    /// <summary>Card metadata</summary>
    public Card? Card { get; set; }

    /// <summary>PayPal payment attempt metadata</summary>
    public TransactionPaypal? Paypal { get; set; }
}
