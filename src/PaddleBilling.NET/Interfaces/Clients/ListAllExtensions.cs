using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>
/// <c>ListAll…Async</c> methods that follow Paddle's cursor pagination for every paginated list.
/// Each one yields every entity across all pages, requesting the next page only when you enumerate past the current one.
/// </summary>
public static class ListAllExtensions
{
    /// <summary>Every result of <see cref="IApiKeysClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<ApiKey> ListAllAsync(this IApiKeysClient client, ListApiKeysQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<ApiKey, ListApiKeysQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IApiKeysClient.ListRotationsAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="apiKeyId">Passed to <see cref="IApiKeysClient.ListRotationsAsync"/>.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<ApiKeyRotation> ListAllAsync(this IApiKeysClient client, string apiKeyId, ListApiKeyRotationsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));
        if (apiKeyId is null) throw new ArgumentNullException(nameof(apiKeyId));

        return PaddleBillingPagination.ListAllAsync<ApiKeyRotation, ListApiKeyRotationsQuery>(
            (page, token) => client.ListRotationsAsync(apiKeyId, page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IAddressesClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="customerId">Passed to <see cref="IAddressesClient.ListAsync"/>.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<Address> ListAllAsync(this IAddressesClient client, string customerId, ListAddressesQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));
        if (customerId is null) throw new ArgumentNullException(nameof(customerId));

        return PaddleBillingPagination.ListAllAsync<Address, ListAddressesQuery>(
            (page, token) => client.ListAsync(customerId, page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IAdjustmentsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<Adjustment> ListAllAsync(this IAdjustmentsClient client, ListAdjustmentsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<Adjustment, ListAdjustmentsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IBusinessesClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="customerId">Passed to <see cref="IBusinessesClient.ListAsync"/>.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<Business> ListAllAsync(this IBusinessesClient client, string customerId, ListBusinessesQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));
        if (customerId is null) throw new ArgumentNullException(nameof(customerId));

        return PaddleBillingPagination.ListAllAsync<Business, ListBusinessesQuery>(
            (page, token) => client.ListAsync(customerId, page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="ICheckoutDomainsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<CheckoutDomain> ListAllAsync(this ICheckoutDomainsClient client, ListCheckoutDomainsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<CheckoutDomain, ListCheckoutDomainsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IClientTokensClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<ClientToken> ListAllAsync(this IClientTokensClient client, ListClientTokensQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<ClientToken, ListClientTokensQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="ICustomersClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<Customer> ListAllAsync(this ICustomersClient client, ListCustomersQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<Customer, ListCustomersQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IDiscountGroupsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<DiscountGroup> ListAllAsync(this IDiscountGroupsClient client, ListDiscountGroupsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<DiscountGroup, ListDiscountGroupsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IDiscountsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<DiscountIncludes> ListAllAsync(this IDiscountsClient client, ListDiscountsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<DiscountIncludes, ListDiscountsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IEventsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<PaddleEvent> ListAllAsync(this IEventsClient client, ListEventsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<PaddleEvent, ListEventsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="INotificationLogsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="notificationId">Passed to <see cref="INotificationLogsClient.ListAsync"/>.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<NotificationLog> ListAllAsync(this INotificationLogsClient client, string notificationId, ListNotificationLogsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));
        if (notificationId is null) throw new ArgumentNullException(nameof(notificationId));

        return PaddleBillingPagination.ListAllAsync<NotificationLog, ListNotificationLogsQuery>(
            (page, token) => client.ListAsync(notificationId, page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="INotificationSettingsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<NotificationSetting> ListAllAsync(this INotificationSettingsClient client, ListNotificationSettingsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<NotificationSetting, ListNotificationSettingsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="INotificationsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<Notification> ListAllAsync(this INotificationsClient client, ListNotificationsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<Notification, ListNotificationsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IPaymentMethodsClient.ListCustomerPaymentMethodsAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="customerId">Passed to <see cref="IPaymentMethodsClient.ListCustomerPaymentMethodsAsync"/>.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<CustomerPaymentMethod> ListAllCustomerPaymentMethodsAsync(this IPaymentMethodsClient client, string customerId, ListCustomerPaymentMethodsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));
        if (customerId is null) throw new ArgumentNullException(nameof(customerId));

        return PaddleBillingPagination.ListAllAsync<CustomerPaymentMethod, ListCustomerPaymentMethodsQuery>(
            (page, token) => client.ListCustomerPaymentMethodsAsync(customerId, page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IPricesClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<PriceIncludes> ListAllAsync(this IPricesClient client, ListPricesQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<PriceIncludes, ListPricesQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IProductsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<ProductIncludes> ListAllAsync(this IProductsClient client, ListProductsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<ProductIncludes, ListProductsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IReportsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<Report> ListAllAsync(this IReportsClient client, ListReportsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<Report, ListReportsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="ISimulationRunEventsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="simulationId">Passed to <see cref="ISimulationRunEventsClient.ListAsync"/>.</param>
    /// <param name="simulationRunId">Passed to <see cref="ISimulationRunEventsClient.ListAsync"/>.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<SimulationEvent> ListAllAsync(this ISimulationRunEventsClient client, string simulationId, string simulationRunId, ListSimulationsEventsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));
        if (simulationId is null) throw new ArgumentNullException(nameof(simulationId));
        if (simulationRunId is null) throw new ArgumentNullException(nameof(simulationRunId));

        return PaddleBillingPagination.ListAllAsync<SimulationEvent, ListSimulationsEventsQuery>(
            (page, token) => client.ListAsync(simulationId, simulationRunId, page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="ISimulationRunsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="simulationId">Passed to <see cref="ISimulationRunsClient.ListAsync"/>.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<SimulationRun> ListAllAsync(this ISimulationRunsClient client, string simulationId, ListSimulationRunsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));
        if (simulationId is null) throw new ArgumentNullException(nameof(simulationId));

        return PaddleBillingPagination.ListAllAsync<SimulationRun, ListSimulationRunsQuery>(
            (page, token) => client.ListAsync(simulationId, page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="ISimulationsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<Simulation> ListAllAsync(this ISimulationsClient client, ListSimulationsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<Simulation, ListSimulationsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="ISubscriptionHistoryClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="subscriptionId">Passed to <see cref="ISubscriptionHistoryClient.ListAsync"/>.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<SubscriptionHistory> ListAllAsync(this ISubscriptionHistoryClient client, string subscriptionId, ListSubscriptionHistoryQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));
        if (subscriptionId is null) throw new ArgumentNullException(nameof(subscriptionId));

        return PaddleBillingPagination.ListAllAsync<SubscriptionHistory, ListSubscriptionHistoryQuery>(
            (page, token) => client.ListAsync(subscriptionId, page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="ISubscriptionsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<Subscription> ListAllAsync(this ISubscriptionsClient client, ListSubscriptionsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<Subscription, ListSubscriptionsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="ITransactionsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<TransactionIncludes> ListAllAsync(this ITransactionsClient client, ListTransactionsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<TransactionIncludes, ListTransactionsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }

    /// <summary>Every result of <see cref="IVerificationsClient.ListAsync"/>, across all pages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="query">Filters applied to every page. It is copied, never modified.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static IAsyncEnumerable<Verification> ListAllAsync(this IVerificationsClient client, ListVerificationsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (client is null) throw new ArgumentNullException(nameof(client));

        return PaddleBillingPagination.ListAllAsync<Verification, ListVerificationsQuery>(
            (page, token) => client.ListAsync(page, token),
            query,
            cancellationToken);
    }
}
