using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>How a generated PDF link opens: as a download (attachment) or in the browser (inline).</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<Disposition>))]
public enum Disposition
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Generated URL downloads the PDF as an attachment. Browsers typically automatically save the PDF.</summary>
    [JsonStringEnumMemberName("attachment")]
    Attachment,

    /// <summary>Generated URL displays the PDF inline in the browser. Browsers typically open the PDF in the current tab.</summary>
    [JsonStringEnumMemberName("inline")]
    Inline,
}
