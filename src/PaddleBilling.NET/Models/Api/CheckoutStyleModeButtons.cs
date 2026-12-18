namespace PaddleBilling.NET.Models;

/// <summary>Styling of the checkout buttons.</summary>
public sealed class CheckoutStyleModeButtons
{
    /// <summary>Styling of the payment method selector.</summary>
    public CheckoutStyleModeButtonsPaymentMethod? PaymentMethod { get; set; }

    /// <summary>Styling of the primary button.</summary>
    public CheckoutStyleModeButton? Primary { get; set; }

    /// <summary>Styling of the secondary button.</summary>
    public CheckoutStyleModeButton? Secondary { get; set; }
}
