using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of verifications. Use the query parameters to page through results. Filter by verification_type=onboarding and use the returned verification's status to check whether your account is ready for live payments or needs action.</summary>
public interface IVerificationsClient : IApiClient
{
    /// <summary>List verifications. <c>GET /verifications</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<Verification>> ListAsync(ListVerificationsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get a verification. <c>GET /verifications/{verification_id}</c>.</summary>
    /// <param name="verificationId">verification_id.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Verification>> GetAsync(string verificationId, CancellationToken cancellationToken = default);
}
