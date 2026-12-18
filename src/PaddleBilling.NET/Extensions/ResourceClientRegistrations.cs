using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Interfaces.Clients;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace PaddleBilling.NET.Extensions;

internal static class ResourceClientRegistrations
{
    internal static void Register(IServiceCollection services)
    {
        Add<IAccountClient>(services, http => new AccountClient(http));
        Add<IAddressesClient>(services, http => new AddressesClient(http));
        Add<IAdjustmentsClient>(services, http => new AdjustmentsClient(http));
        Add<IApiKeysClient>(services, http => new ApiKeysClient(http));
        Add<IApiRootClient>(services, http => new ApiRootClient(http));
        Add<IBusinessesClient>(services, http => new BusinessesClient(http));
        Add<ICheckoutDomainsClient>(services, http => new CheckoutDomainsClient(http));
        Add<ICheckoutStylesClient>(services, http => new CheckoutStylesClient(http));
        Add<IClientTokensClient>(services, http => new ClientTokensClient(http));
        Add<ICountriesClient>(services, http => new CountriesClient(http));
        Add<ICurrenciesClient>(services, http => new CurrenciesClient(http));
        Add<ICustomerPortalsClient>(services, http => new CustomerPortalsClient(http));
        Add<ICustomersClient>(services, http => new CustomersClient(http));
        Add<IDiscountGroupsClient>(services, http => new DiscountGroupsClient(http));
        Add<IDiscountsClient>(services, http => new DiscountsClient(http));
        Add<IEventTypesClient>(services, http => new EventTypesClient(http));
        Add<IEventsClient>(services, http => new EventsClient(http));
        Add<IIpAddressesClient>(services, http => new IpAddressesClient(http));
        Add<IMetricsClient>(services, http => new MetricsClient(http));
        Add<INotificationLogsClient>(services, http => new NotificationLogsClient(http));
        Add<INotificationSettingsClient>(services, http => new NotificationSettingsClient(http));
        Add<INotificationsClient>(services, http => new NotificationsClient(http));
        Add<IPaymentMethodsClient>(services, http => new PaymentMethodsClient(http));
        Add<IPricesClient>(services, http => new PricesClient(http));
        Add<IPricingPreviewClient>(services, http => new PricingPreviewClient(http));
        Add<IProductsClient>(services, http => new ProductsClient(http));
        Add<IReportsClient>(services, http => new ReportsClient(http));
        Add<ISettingsClient>(services, http => new SettingsClient(http));
        Add<ISimulationRunEventsClient>(services, http => new SimulationRunEventsClient(http));
        Add<ISimulationRunsClient>(services, http => new SimulationRunsClient(http));
        Add<ISimulationTypesClient>(services, http => new SimulationTypesClient(http));
        Add<ISimulationsClient>(services, http => new SimulationsClient(http));
        Add<ISubscriptionHistoryClient>(services, http => new SubscriptionHistoryClient(http));
        Add<ISubscriptionsClient>(services, http => new SubscriptionsClient(http));
        Add<ITransactionsClient>(services, http => new TransactionsClient(http));
        Add<IVerificationsClient>(services, http => new VerificationsClient(http));
    }

    // Transient, built on the SDK's one named HttpClient. TryAdd keeps a client the app registered first.
    private static void Add<T>(IServiceCollection services, Func<HttpClient, T> create)
        where T : class
        => services.TryAddTransient(serviceProvider => create(
            serviceProvider
                .GetRequiredService<IHttpClientFactory>()
                .CreateClient(ServiceCollectionExtensions.HttpClientName)));
}
