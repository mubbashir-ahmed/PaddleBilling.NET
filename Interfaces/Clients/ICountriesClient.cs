using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a list of countries known to the Paddle platform, including the currency used for automatic price conversion and whether Paddle supports sales to customers there. The response is not paginated.</summary>
public interface ICountriesClient : IApiClient
{
    /// <summary>List Paddle countries. <c>GET /countries</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<CountryDefinition>> ListAsync(CancellationToken cancellationToken = default);
}
