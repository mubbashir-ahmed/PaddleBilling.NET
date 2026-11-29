using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns the business identity of the account that you're authenticated as.</summary>
public interface IAccountClient : IApiClient
{
    /// <summary>Get account. <c>GET /account</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<AccountDetails>> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Update account. <c>PATCH /account</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<AccountDetails>> PatchAsync(AccountDetailsUpdate body, CancellationToken cancellationToken = default);
}
