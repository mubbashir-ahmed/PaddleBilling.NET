using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing reports endpoints. Each method names the operation and path it sends.</summary>
public interface IReportsClient : IApiClient
{
    /// <summary>List reports. <c>GET /reports</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<Report>> ListAsync(ListReportsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a report. <c>POST /reports</c>.</summary>
    /// <param name="body">The report to create. Assign a derived type such as <see cref="ReportTransactionsCreateModel"/>.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Report>> CreateAsync(ReportCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get a report. <c>GET /reports/{report_id}</c>.</summary>
    /// <param name="reportId">Paddle ID of the report entity.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="reportId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="reportId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<Report>> GetAsync(string reportId, CancellationToken cancellationToken = default);

    /// <summary>Get a CSV file for a report. <c>GET /reports/{report_id}/download-url</c>.</summary>
    /// <param name="reportId">Paddle ID of the report entity.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <exception cref="ArgumentNullException"><paramref name="reportId"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="reportId"/> is empty, whitespace, <c>.</c> or <c>..</c>.</exception>
    Task<PaddleBillingResponse<DownloadUrl>> GetCsvAsync(string reportId, CancellationToken cancellationToken = default);
}
