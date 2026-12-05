namespace PaddleBilling.NET.Models;

/// <summary>Shared styling of the checkout buttons.</summary>
public sealed class CheckoutStyleSharedButtons
{
    /// <summary>Whether the primary and secondary buttons show a focus ring. The ring color can't be changed. Default: true.</summary>
    public bool? FocusEnabled { get; set; }

    /// <summary>Shared styling of the primary button.</summary>
    public CheckoutStyleSharedButton? Primary { get; set; }

    /// <summary>Shared styling of the secondary button.</summary>
    public CheckoutStyleSharedButton? Secondary { get; set; }

    /// <summary>Width of the primary and secondary buttons. Default: 100%.</summary>
    public string? Width { get; set; }
}
