using PaddleBilling.NET.Clients;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using Microsoft.Extensions.DependencyInjection;

namespace PaddleBilling.NET.Extensions;

internal static class GeneratedResourceClients
{
    internal static readonly string[] Names =
    {
        nameof(IAccountClient),
        nameof(IAddressesClient),
        nameof(IAdjustmentsClient),
        nameof(IApiKeysClient),
        nameof(IApiRootClient),
        nameof(IBusinessesClient),
        nameof(ICheckoutDomainsClient),
        nameof(ICheckoutStylesClient),
        nameof(IClientTokensClient),
        nameof(ICountriesClient),
        nameof(ICurrenciesClient),
        nameof(ICustomerPortalsClient),
        nameof(ICustomersClient),
        nameof(IDiscountGroupsClient),
        nameof(IDiscountsClient),
        nameof(IEventTypesClient),
        nameof(IEventsClient),
        nameof(IIpAddressesClient),
        nameof(IMetricsClient),
        nameof(INotificationLogsClient),
        nameof(INotificationSettingsClient),
        nameof(INotificationsClient),
        nameof(IPaymentMethodsClient),
        nameof(IPricesClient),
        nameof(IPricingPreviewClient),
        nameof(IProductsClient),
        nameof(IReportsClient),
        nameof(ISettingsClient),
        nameof(ISimulationRunEventsClient),
        nameof(ISimulationRunsClient),
        nameof(ISimulationTypesClient),
        nameof(ISimulationsClient),
        nameof(ISubscriptionHistoryClient),
        nameof(ISubscriptionsClient),
        nameof(ITransactionsClient),
        nameof(IVerificationsClient),
    };

    internal static IHttpClientBuilder Register(IServiceCollection services, Action<IServiceProvider, HttpClient> configure)
    {
        IHttpClientBuilder last = null!;
        last = Register<IAccountClient, AccountClient>(services, configure);
        last = Register<IAddressesClient, AddressesClient>(services, configure);
        last = Register<IAdjustmentsClient, AdjustmentsClient>(services, configure);
        last = Register<IApiKeysClient, ApiKeysClient>(services, configure);
        last = Register<IApiRootClient, ApiRootClient>(services, configure);
        last = Register<IBusinessesClient, BusinessesClient>(services, configure);
        last = Register<ICheckoutDomainsClient, CheckoutDomainsClient>(services, configure);
        last = Register<ICheckoutStylesClient, CheckoutStylesClient>(services, configure);
        last = Register<IClientTokensClient, ClientTokensClient>(services, configure);
        last = Register<ICountriesClient, CountriesClient>(services, configure);
        last = Register<ICurrenciesClient, CurrenciesClient>(services, configure);
        last = Register<ICustomerPortalsClient, CustomerPortalsClient>(services, configure);
        last = Register<ICustomersClient, CustomersClient>(services, configure);
        last = Register<IDiscountGroupsClient, DiscountGroupsClient>(services, configure);
        last = Register<IDiscountsClient, DiscountsClient>(services, configure);
        last = Register<IEventTypesClient, EventTypesClient>(services, configure);
        last = Register<IEventsClient, EventsClient>(services, configure);
        last = Register<IIpAddressesClient, IpAddressesClient>(services, configure);
        last = Register<IMetricsClient, MetricsClient>(services, configure);
        last = Register<INotificationLogsClient, NotificationLogsClient>(services, configure);
        last = Register<INotificationSettingsClient, NotificationSettingsClient>(services, configure);
        last = Register<INotificationsClient, NotificationsClient>(services, configure);
        last = Register<IPaymentMethodsClient, PaymentMethodsClient>(services, configure);
        last = Register<IPricesClient, PricesClient>(services, configure);
        last = Register<IPricingPreviewClient, PricingPreviewClient>(services, configure);
        last = Register<IProductsClient, ProductsClient>(services, configure);
        last = Register<IReportsClient, ReportsClient>(services, configure);
        last = Register<ISettingsClient, SettingsClient>(services, configure);
        last = Register<ISimulationRunEventsClient, SimulationRunEventsClient>(services, configure);
        last = Register<ISimulationRunsClient, SimulationRunsClient>(services, configure);
        last = Register<ISimulationTypesClient, SimulationTypesClient>(services, configure);
        last = Register<ISimulationsClient, SimulationsClient>(services, configure);
        last = Register<ISubscriptionHistoryClient, SubscriptionHistoryClient>(services, configure);
        last = Register<ISubscriptionsClient, SubscriptionsClient>(services, configure);
        last = Register<ITransactionsClient, TransactionsClient>(services, configure);
        last = Register<IVerificationsClient, VerificationsClient>(services, configure);
        return last;
    }

    private static IHttpClientBuilder Register<TInterface, TImplementation>(
        IServiceCollection services,
        Action<IServiceProvider, HttpClient> configure)
        where TInterface : class
        where TImplementation : class, TInterface
    {
        return services.AddHttpClient<TInterface, TImplementation>(configure)
            .AddHttpMessageHandler<PaddleBillingAuthenticationHandler>()
            .AddHttpMessageHandler<PaddleBillingUserAgentHandler>();
    }
}
