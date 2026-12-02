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
    public Task<PaddleBillingListResponse<Report>> ListAsync(ListReportsQuery? query = null, CancellationToken cancellationToken = default)
    {
        var path = ApiEndpoints.ListReports;
        return GetListAsync<Report>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Report>> CreateAsync(ReportCreate body, CancellationToken cancellationToken = default)
    {
        if (body is null) throw new ArgumentNullException(nameof(body));

        var path = ApiEndpoints.CreateReport;
        return PostAsync<Report>(path, body, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<Report>> GetAsync(string reportId, CancellationToken cancellationToken = default)
    {
        if (reportId is null) throw new ArgumentNullException(nameof(reportId));

        var path = ApiEndpoints.GetReport;
        path = path.Replace("{report_id}", Uri.EscapeDataString(reportId));

        return GetAsync<Report>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<DownloadUrl>> GetCsvAsync(string reportId, CancellationToken cancellationToken = default)
    {
        if (reportId is null) throw new ArgumentNullException(nameof(reportId));

        var path = ApiEndpoints.GetReportCsv;
        path = path.Replace("{report_id}", Uri.EscapeDataString(reportId));

        return GetAsync<DownloadUrl>(path, null, cancellationToken);
    }
}
