using PaddleBilling.NET.Interfaces.Clients;

namespace PaddleBilling.NET.Clients;

/// <summary>Default <see cref="IPaddleBillingClient"/> implementation.</summary>
public sealed class PaddleBillingClient : IPaddleBillingClient
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingClient"/> class.</summary>
    public PaddleBillingClient(
        IAccountClient account, 
        IAddressesClient addresses, 
        IAdjustmentsClient adjustments, 
        IApiKeysClient apiKeys, 
        IApiRootClient apiRoot, 
        IBusinessesClient businesses, 
        ICheckoutDomainsClient checkoutDomains, 
        ICheckoutStylesClient checkoutStyles, 
        IClientTokensClient clientTokens, 
        ICountriesClient countries, 
        ICurrenciesClient currencies, 
        ICustomerPortalsClient customerPortals, 
        ICustomersClient customers, 
        IDiscountGroupsClient discountGroups, 
        IDiscountsClient discounts, 
        IEventTypesClient eventTypes, 
        IEventsClient events, 
        IIpAddressesClient ipAddresses, 
        IMetricsClient metrics, 
        INotificationLogsClient notificationLogs, 
        INotificationSettingsClient notificationSettings, 
        INotificationsClient notifications, 
        IPaymentMethodsClient paymentMethods, 
        IPricesClient prices, 
        IPricingPreviewClient pricingPreview, 
        IProductsClient products, 
        IReportsClient reports, 
        ISettingsClient settings, 
        ISimulationRunEventsClient simulationRunEvents, 
        ISimulationRunsClient simulationRuns, 
        ISimulationTypesClient simulationTypes, 
        ISimulationsClient simulations, 
        ISubscriptionHistoryClient subscriptionHistory, 
        ISubscriptionsClient subscriptions, 
        ITransactionsClient transactions, 
        IVerificationsClient verifications)
    {
        Account = account ?? throw new ArgumentNullException(nameof(account));
        Addresses = addresses ?? throw new ArgumentNullException(nameof(addresses));
        Adjustments = adjustments ?? throw new ArgumentNullException(nameof(adjustments));
        ApiKeys = apiKeys ?? throw new ArgumentNullException(nameof(apiKeys));
        ApiRoot = apiRoot ?? throw new ArgumentNullException(nameof(apiRoot));
        Businesses = businesses ?? throw new ArgumentNullException(nameof(businesses));
        CheckoutDomains = checkoutDomains ?? throw new ArgumentNullException(nameof(checkoutDomains));
        CheckoutStyles = checkoutStyles ?? throw new ArgumentNullException(nameof(checkoutStyles));
        ClientTokens = clientTokens ?? throw new ArgumentNullException(nameof(clientTokens));
        Countries = countries ?? throw new ArgumentNullException(nameof(countries));
        Currencies = currencies ?? throw new ArgumentNullException(nameof(currencies));
        CustomerPortals = customerPortals ?? throw new ArgumentNullException(nameof(customerPortals));
        Customers = customers ?? throw new ArgumentNullException(nameof(customers));
        DiscountGroups = discountGroups ?? throw new ArgumentNullException(nameof(discountGroups));
        Discounts = discounts ?? throw new ArgumentNullException(nameof(discounts));
        EventTypes = eventTypes ?? throw new ArgumentNullException(nameof(eventTypes));
        Events = events ?? throw new ArgumentNullException(nameof(events));
        IpAddresses = ipAddresses ?? throw new ArgumentNullException(nameof(ipAddresses));
        Metrics = metrics ?? throw new ArgumentNullException(nameof(metrics));
        NotificationLogs = notificationLogs ?? throw new ArgumentNullException(nameof(notificationLogs));
        NotificationSettings = notificationSettings ?? throw new ArgumentNullException(nameof(notificationSettings));
        Notifications = notifications ?? throw new ArgumentNullException(nameof(notifications));
        PaymentMethods = paymentMethods ?? throw new ArgumentNullException(nameof(paymentMethods));
        Prices = prices ?? throw new ArgumentNullException(nameof(prices));
        PricingPreview = pricingPreview ?? throw new ArgumentNullException(nameof(pricingPreview));
        Products = products ?? throw new ArgumentNullException(nameof(products));
        Reports = reports ?? throw new ArgumentNullException(nameof(reports));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
        SimulationRunEvents = simulationRunEvents ?? throw new ArgumentNullException(nameof(simulationRunEvents));
        SimulationRuns = simulationRuns ?? throw new ArgumentNullException(nameof(simulationRuns));
        SimulationTypes = simulationTypes ?? throw new ArgumentNullException(nameof(simulationTypes));
        Simulations = simulations ?? throw new ArgumentNullException(nameof(simulations));
        SubscriptionHistory = subscriptionHistory ?? throw new ArgumentNullException(nameof(subscriptionHistory));
        Subscriptions = subscriptions ?? throw new ArgumentNullException(nameof(subscriptions));
        Transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
        Verifications = verifications ?? throw new ArgumentNullException(nameof(verifications));
    }

    /// <inheritdoc />
    public IAccountClient Account { get; }
    /// <inheritdoc />
    public IAddressesClient Addresses { get; }
    /// <inheritdoc />
    public IAdjustmentsClient Adjustments { get; }
    /// <inheritdoc />
    public IApiKeysClient ApiKeys { get; }
    /// <inheritdoc />
    public IApiRootClient ApiRoot { get; }
    /// <inheritdoc />
    public IBusinessesClient Businesses { get; }
    /// <inheritdoc />
    public ICheckoutDomainsClient CheckoutDomains { get; }
    /// <inheritdoc />
    public ICheckoutStylesClient CheckoutStyles { get; }
    /// <inheritdoc />
    public IClientTokensClient ClientTokens { get; }
    /// <inheritdoc />
    public ICountriesClient Countries { get; }
    /// <inheritdoc />
    public ICurrenciesClient Currencies { get; }
    /// <inheritdoc />
    public ICustomerPortalsClient CustomerPortals { get; }
    /// <inheritdoc />
    public ICustomersClient Customers { get; }
    /// <inheritdoc />
    public IDiscountGroupsClient DiscountGroups { get; }
    /// <inheritdoc />
    public IDiscountsClient Discounts { get; }
    /// <inheritdoc />
    public IEventTypesClient EventTypes { get; }
    /// <inheritdoc />
    public IEventsClient Events { get; }
    /// <inheritdoc />
    public IIpAddressesClient IpAddresses { get; }
    /// <inheritdoc />
    public IMetricsClient Metrics { get; }
    /// <inheritdoc />
    public INotificationLogsClient NotificationLogs { get; }
    /// <inheritdoc />
    public INotificationSettingsClient NotificationSettings { get; }
    /// <inheritdoc />
    public INotificationsClient Notifications { get; }
    /// <inheritdoc />
    public IPaymentMethodsClient PaymentMethods { get; }
    /// <inheritdoc />
    public IPricesClient Prices { get; }
    /// <inheritdoc />
    public IPricingPreviewClient PricingPreview { get; }
    /// <inheritdoc />
    public IProductsClient Products { get; }
    /// <inheritdoc />
    public IReportsClient Reports { get; }
    /// <inheritdoc />
    public ISettingsClient Settings { get; }
    /// <inheritdoc />
    public ISimulationRunEventsClient SimulationRunEvents { get; }
    /// <inheritdoc />
    public ISimulationRunsClient SimulationRuns { get; }
    /// <inheritdoc />
    public ISimulationTypesClient SimulationTypes { get; }
    /// <inheritdoc />
    public ISimulationsClient Simulations { get; }
    /// <inheritdoc />
    public ISubscriptionHistoryClient SubscriptionHistory { get; }
    /// <inheritdoc />
    public ISubscriptionsClient Subscriptions { get; }
    /// <inheritdoc />
    public ITransactionsClient Transactions { get; }
    /// <inheritdoc />
    public IVerificationsClient Verifications { get; }
}
