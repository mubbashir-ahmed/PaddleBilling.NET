using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>
/// Calls the Paddle Billing inline checkout styles endpoints. These styles also apply to hosted checkouts.
/// Overlay checkout styles are separate: see <see cref="ISettingsClient.GetCheckoutStylesOverlayAsync"/>.
/// </summary>
public interface ICheckoutStylesClient : IApiClient
{
    /// <summary>Get inline checkout style settings. <c>GET /checkout-styles</c>. Includes the defaults for anything you haven't changed.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutStyle>> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Update inline checkout style settings. <c>PATCH /checkout-styles</c>. Set only the properties you want to change;
    /// the rest keep their current value. To go back to a default, send the default value.
    /// </summary>
    /// <param name="body">The settings to change.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CheckoutStyle>> UpdateAsync(CheckoutStyle body, CancellationToken cancellationToken = default);
}
