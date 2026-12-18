namespace PaddleBilling.NET.Models;

/// <summary>Descriptors a customer may see on their statement, composed by Paddle.</summary>
public sealed class StatementDescriptorPreview
{
    /// <summary>Descriptor shown for most payments: the Paddle prefix followed directly by name.</summary>
    public string? Default { get; set; }

    /// <summary>Descriptor shown when the payment is made with PayPal.</summary>
    public string? Paypal { get; set; }
}
