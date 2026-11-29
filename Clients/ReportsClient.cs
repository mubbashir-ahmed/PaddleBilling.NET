using System.Text.Json;
using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IReportsClient"/>
public sealed class ReportsClient : ApiClientBase, IReportsClient
{
    /// <summary>Initializes a new instance of the <see cref="ReportsClient"/> class.</summary>
    public ReportsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<JsonElement>> ListAsync(ListReportsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListReports;
        return GetListAsync<JsonElement>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<JsonElement>> CreateAsync(JsonElement body, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.CreateReport;
        return PostAsync<JsonElement>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<JsonElement>> GetAsync(string reportId, CancellationToken cancellationToken = default)
    {
        if (reportId is null) throw new ArgumentNullException(nameof(reportId));

        var path = ApiEndpoints.GetReport;
        path = path.Replace("{report_id}", Uri.EscapeDataString(reportId));

        return GetAsync<JsonElement>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<GetReportCsvData>> GetCsvAsync(string reportId, CancellationToken cancellationToken = default)
    {
        if (reportId is null) throw new ArgumentNullException(nameof(reportId));

        var path = ApiEndpoints.GetReportCsv;
        path = path.Replace("{report_id}", Uri.EscapeDataString(reportId));

        return GetAsync<GetReportCsvData>(path, null, cancellationToken);
    }
}
