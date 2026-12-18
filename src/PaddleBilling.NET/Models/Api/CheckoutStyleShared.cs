namespace PaddleBilling.NET.Models;

/// <summary>Settings that apply in both light and dark mode, like font, sizes, borders, and layout.</summary>
public sealed class CheckoutStyleShared
{
    /// <summary>Shared styling of the checkout buttons.</summary>
    public CheckoutStyleSharedButtons? Buttons { get; set; }

    /// <summary>Font, maximum width, and padding for the whole checkout.</summary>
    public CheckoutStyleSharedGlobals? Globals { get; set; }

    /// <summary>Shared styling of the checkout input fields.</summary>
    public CheckoutStyleSharedInputs? Inputs { get; set; }

    /// <summary>Shared styling of the checkout field labels.</summary>
    public CheckoutStyleSharedLabels? Labels { get; set; }

    /// <summary>Text size of checkout links.</summary>
    public CheckoutStyleSharedLinks? Links { get; set; }

    /// <summary>Shared styling of checkout messages.</summary>
    public CheckoutStyleSharedNotifications? Notifications { get; set; }
}
