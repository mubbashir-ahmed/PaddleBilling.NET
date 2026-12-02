using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing countries endpoints. Each method names the operation and path it sends.</summary>
public interface ICountriesClient : IApiClient
{
    /// <summary>List Paddle countries. <c>GET /countries</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<CountryDefinition>> ListAsync(CancellationToken cancellationToken = default);
}
