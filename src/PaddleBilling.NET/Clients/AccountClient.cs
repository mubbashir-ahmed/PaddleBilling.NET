using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IAccountClient"/>
public sealed class AccountClient : ApiClientBase, IAccountClient
{
    /// <summary>Initializes a new instance of the <see cref="AccountClient"/> class.</summary>
    public AccountClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<AccountDetails>> GetAsync(CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetAccount;
        return GetAsync<AccountDetails>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<AccountDetails>> UpdateAsync(AccountDetailsUpdate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.PatchAccount;
        return PatchAsync<AccountDetails>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    [Obsolete("Use UpdateAsync. Will be removed in v0.4.0.")]
    public Task<PaddleBillingResponse<AccountDetails>> PatchAsync(AccountDetailsUpdate body, CancellationToken cancellationToken = default)
        => UpdateAsync(body, cancellationToken);
}
