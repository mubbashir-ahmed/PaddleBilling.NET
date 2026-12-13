using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing account endpoints. Each method names the operation and path it sends.</summary>
public interface IAccountClient
{
    /// <summary>Get account. <c>GET /account</c>.</summary>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<AccountDetails>> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Update account. <c>PATCH /account</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<AccountDetails>> UpdateAsync(AccountDetailsUpdate body, CancellationToken cancellationToken = default);

    /// <summary>Update account. <c>PATCH /account</c>. Renamed to <see cref="UpdateAsync"/>, like every other update method.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    [Obsolete("Use UpdateAsync. Will be removed in v0.4.0.")]
    Task<PaddleBillingResponse<AccountDetails>> PatchAsync(AccountDetailsUpdate body, CancellationToken cancellationToken = default);
}
