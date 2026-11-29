using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ICountriesClient"/>
public sealed class CountriesClient : ApiClientBase, ICountriesClient
{
    /// <summary>Initializes a new instance of the <see cref="CountriesClient"/> class.</summary>
    public CountriesClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<CountryDefinition>> ListAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListCountries;
        return GetListAsync<CountryDefinition>(path, null, cancellationToken);
    }
}
