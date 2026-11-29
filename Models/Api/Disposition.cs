using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Disposition.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<Disposition>))]
public enum Disposition
{
    /// <summary>Generated URL downloads the PDF as an attachment. Browsers typically automatically save the PDF.</summary>
    [JsonStringEnumMemberName("attachment")]
    Attachment,

    /// <summary>Generated URL displays the PDF inline in the browser. Browsers typically open the PDF in the current tab.</summary>
    [JsonStringEnumMemberName("inline")]
    Inline,
}
