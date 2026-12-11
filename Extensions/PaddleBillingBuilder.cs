using PaddleBilling.NET.Interfaces.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace PaddleBilling.NET.Extensions;

internal sealed class PaddleBillingBuilder : IPaddleBillingBuilder
{
    public PaddleBillingBuilder(IServiceCollection services)
    {
        Services = services;
    }

    public IServiceCollection Services { get; }

    public IPaddleBillingBuilder ConfigureHttpClients(Action<IHttpClientBuilder> configure)
    {
        if (configure is null)
        {
            throw new ArgumentNullException(nameof(configure));
        }

        configure(Services.AddHttpClient(ServiceCollectionExtensions.HttpClientName));
        return this;
    }
}
