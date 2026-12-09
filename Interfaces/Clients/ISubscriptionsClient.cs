using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing subscriptions endpoints. Each method names the operation and path it sends.</summary>
public interface ISubscriptionsClient : IApiClient
{
    /// <summary>List subscriptions. <c>GET /subscriptions</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<Subscription>> ListAsync(ListSubscriptionsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get a subscription. <c>GET /subscriptions/{subscription_id}</c>.</summary>
    /// <param name="subscriptionId">Paddle ID of the subscription entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="subscriptionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subscriptionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<SubscriptionIncludes>> GetAsync(string subscriptionId, GetSubscriptionQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Update a subscription. <c>PATCH /subscriptions/{subscription_id}</c>.</summary>
    /// <param name="subscriptionId">Paddle ID of the subscription entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="subscriptionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subscriptionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Subscription>> UpdateAsync(string subscriptionId, SubscriptionUpdate body, CancellationToken cancellationToken = default);

    /// <summary>Cancel a subscription. <c>POST /subscriptions/{subscription_id}/cancel</c>.</summary>
    /// <param name="subscriptionId">Paddle ID of the subscription entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="subscriptionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subscriptionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Subscription>> CancelAsync(string subscriptionId, SubscriptionCancel body, CancellationToken cancellationToken = default);

    /// <summary>Pause a subscription. <c>POST /subscriptions/{subscription_id}/pause</c>.</summary>
    /// <param name="subscriptionId">Paddle ID of the subscription entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="subscriptionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subscriptionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Subscription>> PauseAsync(string subscriptionId, SubscriptionPause body, CancellationToken cancellationToken = default);

    /// <summary>Resume a paused subscription. <c>POST /subscriptions/{subscription_id}/resume</c>.</summary>
    /// <param name="subscriptionId">Paddle ID of the subscription entity to work with.</param>
    /// <param name="body">When to resume: <see cref="SubscriptionResumeOnDate"/> or <see cref="SubscriptionResumeImmediately"/>. Leave <c>null</c> to resume immediately.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="subscriptionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subscriptionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Subscription>> ResumeAsync(string subscriptionId, SubscriptionResume? body = null, CancellationToken cancellationToken = default);

    /// <summary>Activate a trialing subscription. <c>POST /subscriptions/{subscription_id}/activate</c>.</summary>
    /// <param name="subscriptionId">Paddle ID of the subscription entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="subscriptionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subscriptionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Subscription>> ActivateAsync(string subscriptionId, CancellationToken cancellationToken = default);

    /// <summary>Get a transaction to update payment method. <c>GET /subscriptions/{subscription_id}/update-payment-method-transaction</c>.</summary>
    /// <param name="subscriptionId">Paddle ID of the subscription entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="subscriptionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subscriptionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<SubscriptionTransactionIncludes>> GetUpdatePaymentMethodTransactionAsync(string subscriptionId, CancellationToken cancellationToken = default);

    /// <summary>Preview an update to a subscription. <c>PATCH /subscriptions/{subscription_id}/preview</c>.</summary>
    /// <param name="subscriptionId">Paddle ID of the subscription entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="subscriptionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subscriptionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<SubscriptionPreview>> PreviewUpdateAsync(string subscriptionId, SubscriptionUpdate body, CancellationToken cancellationToken = default);

    /// <summary>Create a one-time charge for a subscription. <c>POST /subscriptions/{subscription_id}/charge</c>.</summary>
    /// <param name="subscriptionId">Paddle ID of the subscription entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="subscriptionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subscriptionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Subscription>> CreateChargeAsync(string subscriptionId, SubscriptionCharge body, CancellationToken cancellationToken = default);

    /// <summary>Preview a one-time charge for a subscription. <c>POST /subscriptions/{subscription_id}/charge/preview</c>.</summary>
    /// <param name="subscriptionId">Paddle ID of the subscription entity to work with.</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="subscriptionId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="subscriptionId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<SubscriptionPreview>> PreviewChargeAsync(string subscriptionId, SubscriptionCharge body, CancellationToken cancellationToken = default);
}
