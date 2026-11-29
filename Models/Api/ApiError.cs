namespace PaddleBilling.NET.Models;

/// <summary>Represents an error.</summary>
public sealed class ApiError
{
    /// <summary>Type of error encountered.</summary>
    public ErrorResponseType? Type { get; set; }

    /// <summary>Short snake case string that describes this error. Use to search the error reference.</summary>
    public string? Code { get; set; }

    /// <summary>Some information about what went wrong as a human-readable string.</summary>
    public string? Detail { get; set; }

    /// <summary>Link to a page in the error reference for this specific error.</summary>
    public string? DocumentationUrl { get; set; }

    /// <summary>List of validation errors. Only returned when there's a validation error.</summary>
    public IReadOnlyList<ApiErrorErrorsItem>? Errors { get; set; }
}
