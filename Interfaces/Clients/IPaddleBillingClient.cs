namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>
/// Root entry point of the Paddle Billing SDK. Exposes every resource client as a property.
/// </summary>
public interface IPaddleBillingClient
{
    /// <summary>Client for Account.</summary>
    IAccountClient Account { get; }
    /// <summary>Client for Addresses.</summary>
    IAddressesClient Addresses { get; }
    /// <summary>Client for Adjustments.</summary>
    IAdjustmentsClient Adjustments { get; }
    /// <summary>Client for API keys and their rotations.</summary>
    IApiKeysClient ApiKeys { get; }
    /// <summary>Client for API root.</summary>
    IApiRootClient ApiRoot { get; }
    /// <summary>Client for Businesses.</summary>
    IBusinessesClient Businesses { get; }
    /// <summary>Client for Checkout domains.</summary>
    ICheckoutDomainsClient CheckoutDomains { get; }
    /// <summary>Client for inline checkout styles.</summary>
    ICheckoutStylesClient CheckoutStyles { get; }
    /// <summary>Client for Client tokens.</summary>
    IClientTokensClient ClientTokens { get; }
    /// <summary>Client for Countries.</summary>
    ICountriesClient Countries { get; }
    /// <summary>Client for Currencies.</summary>
    ICurrenciesClient Currencies { get; }
    /// <summary>Client for Customer portals.</summary>
    ICustomerPortalsClient CustomerPortals { get; }
    /// <summary>Client for Customers.</summary>
    ICustomersClient Customers { get; }
    /// <summary>Client for Discount groups.</summary>
    IDiscountGroupsClient DiscountGroups { get; }
    /// <summary>Client for Discounts.</summary>
    IDiscountsClient Discounts { get; }
    /// <summary>Client for Event types.</summary>
    IEventTypesClient EventTypes { get; }
    /// <summary>Client for Events.</summary>
    IEventsClient Events { get; }
    /// <summary>Client for IP addresses.</summary>
    IIpAddressesClient IpAddresses { get; }
    /// <summary>Client for Metrics.</summary>
    IMetricsClient Metrics { get; }
    /// <summary>Client for Notification logs.</summary>
    INotificationLogsClient NotificationLogs { get; }
    /// <summary>Client for Notification settings.</summary>
    INotificationSettingsClient NotificationSettings { get; }
    /// <summary>Client for Notifications.</summary>
    INotificationsClient Notifications { get; }
    /// <summary>Client for Payment methods.</summary>
    IPaymentMethodsClient PaymentMethods { get; }
    /// <summary>Client for Prices.</summary>
    IPricesClient Prices { get; }
    /// <summary>Client for Pricing preview.</summary>
    IPricingPreviewClient PricingPreview { get; }
    /// <summary>Client for Products.</summary>
    IProductsClient Products { get; }
    /// <summary>Client for Reports.</summary>
    IReportsClient Reports { get; }
    /// <summary>Client for Settings.</summary>
    ISettingsClient Settings { get; }
    /// <summary>Client for Simulation run events.</summary>
    ISimulationRunEventsClient SimulationRunEvents { get; }
    /// <summary>Client for Simulation runs.</summary>
    ISimulationRunsClient SimulationRuns { get; }
    /// <summary>Client for Simulation types.</summary>
    ISimulationTypesClient SimulationTypes { get; }
    /// <summary>Client for Simulations.</summary>
    ISimulationsClient Simulations { get; }
    /// <summary>Client for Subscription history.</summary>
    ISubscriptionHistoryClient SubscriptionHistory { get; }
    /// <summary>Client for Subscriptions.</summary>
    ISubscriptionsClient Subscriptions { get; }
    /// <summary>Client for Transactions.</summary>
    ITransactionsClient Transactions { get; }
    /// <summary>Client for Verifications.</summary>
    IVerificationsClient Verifications { get; }
}
