using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IVerificationsClient"/>
public sealed class VerificationsClient : ApiClientBase, IVerificationsClient
{
    /// <summary>Initializes a new instance of the <see cref="VerificationsClient"/> class.</summary>
    public VerificationsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<Verification>> ListAsync(ListVerificationsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListVerifications;
        return GetListAsync<Verification>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Verification>> GetAsync(string verificationId, CancellationToken cancellationToken = default)
    {
        if (verificationId is null) throw new ArgumentNullException(nameof(verificationId));

        var path = ApiEndpoints.GetVerification;
        path = path.Replace("{verification_id}", Uri.EscapeDataString(verificationId));

        return GetAsync<Verification>(path, null, cancellationToken);
    }
}
