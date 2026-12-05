namespace PaddleBilling.NET.Models;

/// <summary>Inline checkout style settings for your account: settings shared by light and dark mode, and the colors for each mode. These styles also apply to hosted checkouts. Returned by <c>GET /checkout-styles</c>, and used as the body of <c>PATCH /checkout-styles</c>, where you set only the fields to change.</summary>
public sealed class CheckoutStyle
{
    /// <summary>Settings that apply in both light and dark mode, like font, sizes, borders, and layout.</summary>
    public CheckoutStyleShared? Shared { get; set; }

    /// <summary>Colors for each mode.</summary>
    public CheckoutStyleModes? Modes { get; set; }
}
