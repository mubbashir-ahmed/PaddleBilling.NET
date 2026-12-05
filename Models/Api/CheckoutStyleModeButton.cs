namespace PaddleBilling.NET.Models;

/// <summary>Styling of the primary or secondary checkout button in one mode.</summary>
public sealed class CheckoutStyleModeButton
{
    /// <summary>Button background color.</summary>
    public string? BackgroundColor { get; set; }

    /// <summary>Button background color on hover.</summary>
    public string? BackgroundColorHover { get; set; }

    /// <summary>Button border color.</summary>
    public string? BorderColor { get; set; }

    /// <summary>Button border color on hover.</summary>
    public string? BorderColorHover { get; set; }

    /// <summary>Button text color.</summary>
    public string? Color { get; set; }

    /// <summary>Button text color on hover.</summary>
    public string? ColorHover { get; set; }
}
