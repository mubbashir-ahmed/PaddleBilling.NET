namespace PaddleBilling.NET.Models;

/// <summary>ApiErrorErrorsItem.</summary>
public sealed class ApiErrorErrorsItem
{
    /// <summary>Field where validation error occurred.</summary>
    public string? Field { get; set; }

    /// <summary>Information about how the field failed validation.</summary>
    public string? Message { get; set; }
}
