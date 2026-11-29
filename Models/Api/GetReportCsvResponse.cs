namespace PaddleBilling.NET.Models;

/// <summary>GetReportCsvResponse.</summary>
public sealed class GetReportCsvResponse
{
    /// <summary>Information about this response.</summary>
    public Meta? Meta { get; set; }

    /// <summary>data</summary>
    public GetReportCsvData? Data { get; set; }
}
