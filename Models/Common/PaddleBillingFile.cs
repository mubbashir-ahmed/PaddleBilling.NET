namespace PaddleBilling.NET.Models.Common;

/// <summary>
/// A binary response, such as a transaction invoice PDF, an adjustment credit note, or a report CSV.
/// </summary>
public sealed class PaddleBillingFile
{
    /// <summary>Initializes a new instance of the <see cref="PaddleBillingFile"/> class.</summary>
    public PaddleBillingFile(byte[] content, string? contentType, string? fileName)
    {
        Content = content;
        ContentType = contentType;
        FileName = fileName;
    }

    /// <summary>Response body bytes.</summary>
    public byte[] Content { get; }

    /// <summary>Media type, when the response included <c>Content-Type</c>.</summary>
    public string? ContentType { get; }

    /// <summary>File name parsed from <c>Content-Disposition</c>, when present.</summary>
    public string? FileName { get; }
}
