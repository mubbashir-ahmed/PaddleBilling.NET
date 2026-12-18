namespace PaddleBilling.NET.Models;

/// <summary>Colors used when inline checkout opens in light or dark mode.</summary>
public sealed class CheckoutStyleMode
{
    /// <summary>Styling of the checkout buttons.</summary>
    public CheckoutStyleModeButtons? Buttons { get; set; }

    /// <summary>Focus colors for checkout fields.</summary>
    public CheckoutStyleModeGlobals? Globals { get; set; }

    /// <summary>Styling of the checkout input fields.</summary>
    public CheckoutStyleModeInputs? Inputs { get; set; }

    /// <summary>Styling of the checkout field labels.</summary>
    public CheckoutStyleModeLabels? Labels { get; set; }

    /// <summary>Styling of the checkout links.</summary>
    public CheckoutStyleModeLinks? Links { get; set; }

    /// <summary>Colors of checkout messages.</summary>
    public CheckoutStyleModeNotifications? Notifications { get; set; }
}
