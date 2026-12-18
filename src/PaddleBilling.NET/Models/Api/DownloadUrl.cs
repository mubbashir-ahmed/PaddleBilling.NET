namespace PaddleBilling.NET.Models;

/// <summary>
/// A temporary link to a file Paddle generated: a transaction invoice PDF, an adjustment credit note PDF,
/// or a report CSV. Download the file from <see cref="Url"/> with your own HTTP client.
/// </summary>
public sealed class DownloadUrl
{
    /// <summary>
    /// URL of the file. It is not permanent: invoice and credit-note links expire after an hour,
    /// report CSV links after 3 minutes. Request a new one rather than storing it.
    /// </summary>
    public string? Url { get; set; }
}
