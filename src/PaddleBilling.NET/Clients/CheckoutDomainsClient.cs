using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ICheckoutDomainsClient"/>
public sealed class CheckoutDomainsClient : ApiClientBase, ICheckoutDomainsClient
{
    /// <summary>Initializes a new instance of the <see cref="CheckoutDomainsClient"/> class.</summary>
    public CheckoutDomainsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<CheckoutDomain>> ListAsync(ListCheckoutDomainsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListCheckoutDomains;
        return GetListAsync<CheckoutDomain>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutDomain>> GetAsync(string domainId, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetCheckoutDomain;
        path = path.Replace("{domain_id}", EscapePathSegment(domainId, nameof(domainId)));

        return GetAsync<CheckoutDomain>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task DeleteAsync(string domainId, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.DeleteCheckoutDomain;
        path = path.Replace("{domain_id}", EscapePathSegment(domainId, nameof(domainId)));

        return DeleteNoContentAsync(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CheckoutDomain>> VerifyPaymentMethodAsync(string domainId, CheckoutDomainVerifyPaymentMethod body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.VerifyCheckoutDomainPaymentMethod;
        path = path.Replace("{domain_id}", EscapePathSegment(domainId, nameof(domainId)));

        return PostAsync<CheckoutDomain>(path, body, null, cancellationToken);
    }
}
