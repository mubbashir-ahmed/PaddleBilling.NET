using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IBusinessesClient"/>
public sealed class BusinessesClient : ApiClientBase, IBusinessesClient
{
    /// <summary>Initializes a new instance of the <see cref="BusinessesClient"/> class.</summary>
    public BusinessesClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<Business>> ListAsync(string customerId, ListBusinessesQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListBusinesses;
        path = path.Replace("{customer_id}", EscapePathSegment(customerId, nameof(customerId)));

        return GetListAsync<Business>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Business>> CreateAsync(string customerId, BusinessCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateBusiness;
        path = path.Replace("{customer_id}", EscapePathSegment(customerId, nameof(customerId)));

        return PostAsync<Business>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Business>> GetAsync(string businessId, string customerId, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetBusiness;
        path = path.Replace("{business_id}", EscapePathSegment(businessId, nameof(businessId)));
        path = path.Replace("{customer_id}", EscapePathSegment(customerId, nameof(customerId)));

        return GetAsync<Business>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Business>> UpdateAsync(string businessId, string customerId, BusinessUpdate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateBusiness;
        path = path.Replace("{business_id}", EscapePathSegment(businessId, nameof(businessId)));
        path = path.Replace("{customer_id}", EscapePathSegment(customerId, nameof(customerId)));

        return PatchAsync<Business>(path, body, null, cancellationToken);
    }
}
