namespace PaddleBilling.NET.Models;

/// <summary>Colors for each mode.</summary>
public sealed class CheckoutStyleModes
{
    /// <summary>Colors used when inline checkout opens in light mode.</summary>
    public CheckoutStyleMode? Light { get; set; }

    /// <summary>Colors used when inline checkout opens in dark mode.</summary>
    public CheckoutStyleMode? Dark { get; set; }
}
