using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>
/// Calls the Paddle Billing inline checkout styles endpoints. These styles also apply to hosted checkouts.
/// Overlay checkout styles are separate: see <see cref="ISettingsClient.GetCheckoutStylesOverlayAsync"/>.
/// </summary>
public interface ICheckoutStylesClient
{
    /// <summary>Get inline checkout style settings. <c>GET /checkout-styles</c>. Includes the defaults for anything you haven't changed.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutStyle>> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Update inline checkout style settings. <c>PATCH /checkout-styles</c>. Set only the properties you want to change;
    /// the rest keep their current value. To go back to a default, send the default value.
    /// Build a new <see cref="CheckoutStyle"/> rather than sending back the one from <see cref="GetAsync"/>:
    /// a value Paddle added after this SDK version is read as <c>Unrecognized</c>, which cannot be sent.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="body"/> holds an <c>Unrecognized</c> enum value.</exception>
    /// <param name="body">The settings to change.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutStyle>> UpdateAsync(CheckoutStyle body, CancellationToken cancellationToken = default);
}
