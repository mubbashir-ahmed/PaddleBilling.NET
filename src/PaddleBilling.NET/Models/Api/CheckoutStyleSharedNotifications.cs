namespace PaddleBilling.NET.Models;

/// <summary>Shared styling of checkout messages.</summary>
public sealed class CheckoutStyleSharedNotifications
{
    /// <summary>Shape of the message container.</summary>
    public CheckoutStyleSharedNotificationsContainer? Container { get; set; }

    /// <summary>Text size of checkout messages.</summary>
    public CheckoutStyleSharedNotificationsText? Text { get; set; }
}
