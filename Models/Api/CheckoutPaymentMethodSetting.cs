namespace PaddleBilling.NET.Models;

/// <summary>Settings for an individual payment method at checkout.</summary>
public sealed class CheckoutPaymentMethodSetting
{
    /// <summary>Whether this payment method is enabled for checkout. A payment method is offered at checkout only when enabled and available are both true. The stored preference is returned even while available is false.</summary>
    public bool? Enabled { get; set; }

    /// <summary>Whether Paddle offers this payment method on your account. Set by Paddle.</summary>
    public bool? Available { get; set; }
}
