using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IMetricsClient"/>
public sealed class MetricsClient : ApiClientBase, IMetricsClient
{
    /// <summary>Initializes a new instance of the <see cref="MetricsClient"/> class.</summary>
    public MetricsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<MetricEntityDefinition>> ListExploreMetricEntitiesAsync(ListExploreMetricEntitiesQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListExploreMetricEntities;
        return GetListAsync<MetricEntityDefinition>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<MetricsExploreData>> RunExploreMetricsQueryAsync(MetricsExploreRequest body, RunExploreMetricsQueryQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.RunExploreMetricsQuery;
        return PostAsync<MetricsExploreData>(path, body, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<MetricsTimeseriesMonthlyRecurringRevenue>> GetMonthlyRecurringRevenueAsync(GetMetricsMonthlyRecurringRevenueQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetMetricsMonthlyRecurringRevenue;
        return GetAsync<MetricsTimeseriesMonthlyRecurringRevenue>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<MetricsTimeseriesActiveSubscribers>> GetActiveSubscribersAsync(GetMetricsActiveSubscribersQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetMetricsActiveSubscribers;
        return GetAsync<MetricsTimeseriesActiveSubscribers>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<MetricsTimeseriesMonthlyRecurringRevenueChange>> GetMonthlyRecurringRevenueChangeAsync(GetMetricsMonthlyRecurringRevenueChangeQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetMetricsMonthlyRecurringRevenueChange;
        return GetAsync<MetricsTimeseriesMonthlyRecurringRevenueChange>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<MetricsTimeseriesRevenue>> GetRevenueAsync(GetMetricsRevenueQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetMetricsRevenue;
        return GetAsync<MetricsTimeseriesRevenue>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<MetricsTimeseriesRefunds>> GetRefundsAsync(GetMetricsRefundsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetMetricsRefunds;
        return GetAsync<MetricsTimeseriesRefunds>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<MetricsTimeseriesChargebacks>> GetChargebacksAsync(GetMetricsChargebacksQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetMetricsChargebacks;
        return GetAsync<MetricsTimeseriesChargebacks>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<MetricsTimeseriesCheckoutConversion>> GetCheckoutConversionAsync(GetMetricsCheckoutConversionQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.GetMetricsCheckoutConversion;
        return GetAsync<MetricsTimeseriesCheckoutConversion>(path, query, cancellationToken);
    }
}
