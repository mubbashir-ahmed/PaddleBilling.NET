using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a list of currencies that Paddle supports, including the number of decimal places used and the minimum amount that Paddle can process. The response is not paginated.</summary>
public interface ICurrenciesClient : IApiClient
{
    /// <summary>List Paddle currencies. <c>GET /currencies</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<CurrencyDefinition>> ListAsync(CancellationToken cancellationToken = default);
}
