using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IPricesClient"/>
public sealed class PricesClient : ApiClientBase, IPricesClient
{
    /// <summary>Initializes a new instance of the <see cref="PricesClient"/> class.</summary>
    public PricesClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<PriceIncludes>> ListAsync(ListPricesQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListPrices;
        return GetListAsync<PriceIncludes>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Price>> CreateAsync(PriceCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreatePrice;
        return PostAsync<Price>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<PriceWithProductCollectionIncludes>> GetAsync(string priceId, GetPriceQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (priceId is null) throw new ArgumentNullException(nameof(priceId));

        var path = ApiEndpoints.GetPrice;
        path = path.Replace("{price_id}", Uri.EscapeDataString(priceId));

        return GetAsync<PriceWithProductCollectionIncludes>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Price>> UpdateAsync(string priceId, PriceUpdate body, CancellationToken cancellationToken = default)
    {
        if (priceId is null) throw new ArgumentNullException(nameof(priceId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdatePrice;
        path = path.Replace("{price_id}", Uri.EscapeDataString(priceId));

        return PatchAsync<Price>(path, body, null, cancellationToken);
    }
}
