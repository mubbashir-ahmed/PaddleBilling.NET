using System.Text.Json;
using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of reports. Use the query parameters to page through results. By default, Paddle returns reports that are pending or ready. Use the status query parameter to return reports that are failed, expired, or deleted.</summary>
public interface IReportsClient : IApiClient
{
    /// <summary>List reports. <c>GET /reports</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<JsonElement>> ListAsync(ListReportsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a report. <c>POST /reports</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<JsonElement>> CreateAsync(JsonElement body, CancellationToken cancellationToken = default);

    /// <summary>Get a report. <c>GET /reports/{report_id}</c>.</summary>
    /// <param name="reportId">Paddle ID of the report entity..</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<JsonElement>> GetAsync(string reportId, CancellationToken cancellationToken = default);

    /// <summary>Get a CSV file for a report. <c>GET /reports/{report_id}/download-url</c>.</summary>
    /// <param name="reportId">Paddle ID of the report entity..</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<GetReportCsvData>> GetCsvAsync(string reportId, CancellationToken cancellationToken = default);
}
