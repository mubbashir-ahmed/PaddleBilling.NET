using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a list of queryable Explore metrics and their related metadata, including time dimension, the dimensions you can group by, and measures with their allowed aggregations. subscriptions isn't available in sandbox, where it's treated as unknown_entity. By default, Paddle returns all metrics that are available. Use the entity query parameter to return a single one. The response is not paginated.</summary>
public interface IMetricsClient : IApiClient
{
    /// <summary>List Explore metric entities. <c>GET /metrics/explore/entities</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<MetricEntityDefinition>> ListExploreMetricEntitiesAsync(ListExploreMetricEntitiesQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Run an Explore metrics query. <c>POST /metrics/explore</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<MetricsExploreData>> RunExploreMetricsQueryAsync(MetricsExploreRequest body, RunExploreMetricsQueryQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get MRR (monthly recurring revenue) metrics. <c>GET /metrics/monthly-recurring-revenue</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<MetricsTimeseriesMonthlyRecurringRevenue>> GetMonthlyRecurringRevenueAsync(GetMetricsMonthlyRecurringRevenueQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get active subscribers metrics. <c>GET /metrics/active-subscribers</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<MetricsTimeseriesActiveSubscribers>> GetActiveSubscribersAsync(GetMetricsActiveSubscribersQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get MRR change (monthly recurring revenue change) metrics. <c>GET /metrics/monthly-recurring-revenue-change</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<MetricsTimeseriesMonthlyRecurringRevenueChange>> GetMonthlyRecurringRevenueChangeAsync(GetMetricsMonthlyRecurringRevenueChangeQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get net revenue metrics. <c>GET /metrics/revenue</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<MetricsTimeseriesRevenue>> GetRevenueAsync(GetMetricsRevenueQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get refund metrics. <c>GET /metrics/refunds</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<MetricsTimeseriesRefunds>> GetRefundsAsync(GetMetricsRefundsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get chargeback metrics. <c>GET /metrics/chargebacks</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<MetricsTimeseriesChargebacks>> GetChargebacksAsync(GetMetricsChargebacksQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get checkout conversion metrics. <c>GET /metrics/checkout-conversion</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<MetricsTimeseriesCheckoutConversion>> GetCheckoutConversionAsync(GetMetricsCheckoutConversionQuery? query = null, CancellationToken cancellationToken = default);
}
