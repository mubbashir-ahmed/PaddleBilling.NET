using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing currencies endpoints. Each method names the operation and path it sends.</summary>
public interface ICurrenciesClient : IApiClient
{
    /// <summary>List Paddle currencies. <c>GET /currencies</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<CurrencyDefinition>> ListAsync(CancellationToken cancellationToken = default);
}
