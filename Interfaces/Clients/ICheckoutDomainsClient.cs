using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing checkout domains endpoints. Each method names the operation and path it sends.</summary>
public interface ICheckoutDomainsClient : IApiClient
{
    /// <summary>List checkout domains. <c>GET /checkout-domains</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<CheckoutDomain>> ListAsync(ListCheckoutDomainsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get a checkout domain. <c>GET /checkout-domains/{domain_id}</c>.</summary>
    /// <param name="domainId">Paddle ID of the checkout domain entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="domainId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="domainId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<CheckoutDomain>> GetAsync(string domainId, CancellationToken cancellationToken = default);

    /// <summary>Delete a checkout domain. <c>DELETE /checkout-domains/{domain_id}</c>.</summary>
    /// <param name="domainId">Paddle ID of the checkout domain entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="domainId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="domainId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task DeleteAsync(string domainId, CancellationToken cancellationToken = default);

    /// <summary>Verify a payment method for a checkout domain. <c>POST /checkout-domains/{domain_id}/verify-payment-method</c>.</summary>
    /// <param name="domainId">Paddle ID of the checkout domain entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="domainId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="domainId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<CheckoutDomain>> VerifyPaymentMethodAsync(string domainId, CheckoutDomainVerifyPaymentMethod body, CancellationToken cancellationToken = default);
}
