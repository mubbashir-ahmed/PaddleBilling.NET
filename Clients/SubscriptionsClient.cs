using System.Text.Json;
using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="ISubscriptionsClient"/>
public sealed class SubscriptionsClient : ApiClientBase, ISubscriptionsClient
{
    /// <summary>Initializes a new instance of the <see cref="SubscriptionsClient"/> class.</summary>
    public SubscriptionsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<Subscription>> ListAsync(ListSubscriptionsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListSubscriptions;
        return GetListAsync<Subscription>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<SubscriptionIncludes>> GetAsync(string subscriptionId, GetSubscriptionQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (subscriptionId is null) throw new ArgumentNullException(nameof(subscriptionId));

        var path = ApiEndpoints.GetSubscription;
        path = path.Replace("{subscription_id}", Uri.EscapeDataString(subscriptionId));

        return GetAsync<SubscriptionIncludes>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Subscription>> UpdateAsync(string subscriptionId, SubscriptionUpdate body, CancellationToken cancellationToken = default)
    {
        if (subscriptionId is null) throw new ArgumentNullException(nameof(subscriptionId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.UpdateSubscription;
        path = path.Replace("{subscription_id}", Uri.EscapeDataString(subscriptionId));

        return PatchAsync<Subscription>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Subscription>> CancelAsync(string subscriptionId, SubscriptionCancel body, CancellationToken cancellationToken = default)
    {
        if (subscriptionId is null) throw new ArgumentNullException(nameof(subscriptionId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CancelSubscription;
        path = path.Replace("{subscription_id}", Uri.EscapeDataString(subscriptionId));

        return PostAsync<Subscription>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Subscription>> PauseAsync(string subscriptionId, SubscriptionPause body, CancellationToken cancellationToken = default)
    {
        if (subscriptionId is null) throw new ArgumentNullException(nameof(subscriptionId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.PauseSubscription;
        path = path.Replace("{subscription_id}", Uri.EscapeDataString(subscriptionId));

        return PostAsync<Subscription>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Subscription>> ResumeAsync(string subscriptionId, JsonElement body, CancellationToken cancellationToken = default)
    {
        if (subscriptionId is null) throw new ArgumentNullException(nameof(subscriptionId));
        var path = ApiEndpoints.ResumeSubscription;
        path = path.Replace("{subscription_id}", Uri.EscapeDataString(subscriptionId));

        return PostAsync<Subscription>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Subscription>> ActivateAsync(string subscriptionId, CancellationToken cancellationToken = default)
    {
        if (subscriptionId is null) throw new ArgumentNullException(nameof(subscriptionId));

        var path = ApiEndpoints.ActivateSubscription;
        path = path.Replace("{subscription_id}", Uri.EscapeDataString(subscriptionId));

        return PostAsync<Subscription>(path, null, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<SubscriptionTransactionIncludes>> GetUpdatePaymentMethodTransactionAsync(string subscriptionId, CancellationToken cancellationToken = default)
    {
        if (subscriptionId is null) throw new ArgumentNullException(nameof(subscriptionId));

        var path = ApiEndpoints.GetSubscriptionUpdatePaymentMethodTransaction;
        path = path.Replace("{subscription_id}", Uri.EscapeDataString(subscriptionId));

        return GetAsync<SubscriptionTransactionIncludes>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<SubscriptionPreview>> PreviewUpdateAsync(string subscriptionId, SubscriptionUpdate body, CancellationToken cancellationToken = default)
    {
        if (subscriptionId is null) throw new ArgumentNullException(nameof(subscriptionId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.PreviewSubscriptionUpdate;
        path = path.Replace("{subscription_id}", Uri.EscapeDataString(subscriptionId));

        return PatchAsync<SubscriptionPreview>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Subscription>> CreateChargeAsync(string subscriptionId, SubscriptionCharge body, CancellationToken cancellationToken = default)
    {
        if (subscriptionId is null) throw new ArgumentNullException(nameof(subscriptionId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateSubscriptionCharge;
        path = path.Replace("{subscription_id}", Uri.EscapeDataString(subscriptionId));

        return PostAsync<Subscription>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<SubscriptionPreview>> PreviewChargeAsync(string subscriptionId, SubscriptionCharge body, CancellationToken cancellationToken = default)
    {
        if (subscriptionId is null) throw new ArgumentNullException(nameof(subscriptionId));
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.PreviewSubscriptionCharge;
        path = path.Replace("{subscription_id}", Uri.EscapeDataString(subscriptionId));

        return PostAsync<SubscriptionPreview>(path, body, null, cancellationToken);
    }
}
