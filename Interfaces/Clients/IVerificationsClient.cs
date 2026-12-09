using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing verifications endpoints. Each method names the operation and path it sends.</summary>
public interface IVerificationsClient : IApiClient
{
    /// <summary>List verifications. <c>GET /verifications</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<Verification>> ListAsync(ListVerificationsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get a verification. <c>GET /verifications/{verification_id}</c>.</summary>
    /// <param name="verificationId">verification_id.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="verificationId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="verificationId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Verification>> GetAsync(string verificationId, CancellationToken cancellationToken = default);
}
