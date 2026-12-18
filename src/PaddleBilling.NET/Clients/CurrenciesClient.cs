using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ICurrenciesClient"/>
public sealed class CurrenciesClient : ApiClientBase, ICurrenciesClient
{
    /// <summary>Initializes a new instance of the <see cref="CurrenciesClient"/> class.</summary>
    public CurrenciesClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<CurrencyDefinition>> ListAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListCurrencies;
        return GetListAsync<CurrencyDefinition>(path, null, cancellationToken);
    }
}
