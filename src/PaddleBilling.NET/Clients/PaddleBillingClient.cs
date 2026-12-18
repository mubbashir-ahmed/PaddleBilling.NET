using PaddleBilling.NET.Extensions;
using PaddleBilling.NET.Interfaces.Clients;

namespace PaddleBilling.NET.Clients;

/// <summary>Default <see cref="IPaddleBillingClient"/> implementation.</summary>
/// <remarks>
/// Every resource client shares one <see cref="HttpClient"/>, created from the SDK's named client
/// (<see cref="ServiceCollectionExtensions.HttpClientName"/>). A resource client is built the first time you use it.
/// It does not use resource clients registered in dependency injection: to fake one in tests, mock
/// <see cref="IPaddleBillingClient"/>, or inject the resource client interface directly.
/// </remarks>
public sealed class PaddleBillingClient : IPaddleBillingClient
{
    private readonly HttpClient _httpClient;
    private IAccountClient? _account;
    private IAddressesClient? _addresses;
    private IAdjustmentsClient? _adjustments;
    private IApiKeysClient? _apiKeys;
    private IApiRootClient? _apiRoot;
    private IBusinessesClient? _businesses;
    private ICheckoutDomainsClient? _checkoutDomains;
    private ICheckoutStylesClient? _checkoutStyles;
    private IClientTokensClient? _clientTokens;
    private ICountriesClient? _countries;
    private ICurrenciesClient? _currencies;
    private ICustomerPortalsClient? _customerPortals;
    private ICustomersClient? _customers;
    private IDiscountGroupsClient? _discountGroups;
    private IDiscountsClient? _discounts;
    private IEventTypesClient? _eventTypes;
    private IEventsClient? _events;
    private IIpAddressesClient? _ipAddresses;
    private IMetricsClient? _metrics;
    private INotificationLogsClient? _notificationLogs;
    private INotificationSettingsClient? _notificationSettings;
    private INotificationsClient? _notifications;
    private IPaymentMethodsClient? _paymentMethods;
    private IPricesClient? _prices;
    private IPricingPreviewClient? _pricingPreview;
    private IProductsClient? _products;
    private IReportsClient? _reports;
    private ISettingsClient? _settings;
    private ISimulationRunEventsClient? _simulationRunEvents;
    private ISimulationRunsClient? _simulationRuns;
    private ISimulationTypesClient? _simulationTypes;
    private ISimulationsClient? _simulations;
    private ISubscriptionHistoryClient? _subscriptionHistory;
    private ISubscriptionsClient? _subscriptions;
    private ITransactionsClient? _transactions;
    private IVerificationsClient? _verifications;

    /// <summary>Initializes a new instance of the <see cref="PaddleBillingClient"/> class.</summary>
    /// <param name="httpClientFactory">Creates the SDK's named <see cref="HttpClient"/>.</param>
    public PaddleBillingClient(IHttpClientFactory httpClientFactory)
    {
        if (httpClientFactory is null)
        {
            throw new ArgumentNullException(nameof(httpClientFactory));
        }

        _httpClient = httpClientFactory.CreateClient(ServiceCollectionExtensions.HttpClientName);
    }

    /// <inheritdoc />
    public IAccountClient Account => _account ??= new AccountClient(_httpClient);

    /// <inheritdoc />
    public IAddressesClient Addresses => _addresses ??= new AddressesClient(_httpClient);

    /// <inheritdoc />
    public IAdjustmentsClient Adjustments => _adjustments ??= new AdjustmentsClient(_httpClient);

    /// <inheritdoc />
    public IApiKeysClient ApiKeys => _apiKeys ??= new ApiKeysClient(_httpClient);

    /// <inheritdoc />
    public IApiRootClient ApiRoot => _apiRoot ??= new ApiRootClient(_httpClient);

    /// <inheritdoc />
    public IBusinessesClient Businesses => _businesses ??= new BusinessesClient(_httpClient);

    /// <inheritdoc />
    public ICheckoutDomainsClient CheckoutDomains => _checkoutDomains ??= new CheckoutDomainsClient(_httpClient);

    /// <inheritdoc />
    public ICheckoutStylesClient CheckoutStyles => _checkoutStyles ??= new CheckoutStylesClient(_httpClient);

    /// <inheritdoc />
    public IClientTokensClient ClientTokens => _clientTokens ??= new ClientTokensClient(_httpClient);

    /// <inheritdoc />
    public ICountriesClient Countries => _countries ??= new CountriesClient(_httpClient);

    /// <inheritdoc />
    public ICurrenciesClient Currencies => _currencies ??= new CurrenciesClient(_httpClient);

    /// <inheritdoc />
    public ICustomerPortalsClient CustomerPortals => _customerPortals ??= new CustomerPortalsClient(_httpClient);

    /// <inheritdoc />
    public ICustomersClient Customers => _customers ??= new CustomersClient(_httpClient);

    /// <inheritdoc />
    public IDiscountGroupsClient DiscountGroups => _discountGroups ??= new DiscountGroupsClient(_httpClient);

    /// <inheritdoc />
    public IDiscountsClient Discounts => _discounts ??= new DiscountsClient(_httpClient);

    /// <inheritdoc />
    public IEventTypesClient EventTypes => _eventTypes ??= new EventTypesClient(_httpClient);

    /// <inheritdoc />
    public IEventsClient Events => _events ??= new EventsClient(_httpClient);

    /// <inheritdoc />
    public IIpAddressesClient IpAddresses => _ipAddresses ??= new IpAddressesClient(_httpClient);

    /// <inheritdoc />
    public IMetricsClient Metrics => _metrics ??= new MetricsClient(_httpClient);

    /// <inheritdoc />
    public INotificationLogsClient NotificationLogs => _notificationLogs ??= new NotificationLogsClient(_httpClient);

    /// <inheritdoc />
    public INotificationSettingsClient NotificationSettings => _notificationSettings ??= new NotificationSettingsClient(_httpClient);

    /// <inheritdoc />
    public INotificationsClient Notifications => _notifications ??= new NotificationsClient(_httpClient);

    /// <inheritdoc />
    public IPaymentMethodsClient PaymentMethods => _paymentMethods ??= new PaymentMethodsClient(_httpClient);

    /// <inheritdoc />
    public IPricesClient Prices => _prices ??= new PricesClient(_httpClient);

    /// <inheritdoc />
    public IPricingPreviewClient PricingPreview => _pricingPreview ??= new PricingPreviewClient(_httpClient);

    /// <inheritdoc />
    public IProductsClient Products => _products ??= new ProductsClient(_httpClient);

    /// <inheritdoc />
    public IReportsClient Reports => _reports ??= new ReportsClient(_httpClient);

    /// <inheritdoc />
    public ISettingsClient Settings => _settings ??= new SettingsClient(_httpClient);

    /// <inheritdoc />
    public ISimulationRunEventsClient SimulationRunEvents => _simulationRunEvents ??= new SimulationRunEventsClient(_httpClient);

    /// <inheritdoc />
    public ISimulationRunsClient SimulationRuns => _simulationRuns ??= new SimulationRunsClient(_httpClient);

    /// <inheritdoc />
    public ISimulationTypesClient SimulationTypes => _simulationTypes ??= new SimulationTypesClient(_httpClient);

    /// <inheritdoc />
    public ISimulationsClient Simulations => _simulations ??= new SimulationsClient(_httpClient);

    /// <inheritdoc />
    public ISubscriptionHistoryClient SubscriptionHistory => _subscriptionHistory ??= new SubscriptionHistoryClient(_httpClient);

    /// <inheritdoc />
    public ISubscriptionsClient Subscriptions => _subscriptions ??= new SubscriptionsClient(_httpClient);

    /// <inheritdoc />
    public ITransactionsClient Transactions => _transactions ??= new TransactionsClient(_httpClient);

    /// <inheritdoc />
    public IVerificationsClient Verifications => _verifications ??= new VerificationsClient(_httpClient);
}
