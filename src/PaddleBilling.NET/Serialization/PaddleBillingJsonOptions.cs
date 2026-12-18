using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace PaddleBilling.NET.Serialization;

/// <summary>
/// Shared <see cref="JsonSerializerOptions"/> tuned for the Paddle Billing JSON API.
/// </summary>
public static class PaddleBillingJsonOptions
{
    /// <summary>
    /// Serializer options reused for every request and response.
    /// Property names are snake_case. Null properties are omitted. Dictionary keys are left untouched
    /// so <c>custom_data</c> round-trips. The instance is read-only; to customise it, copy it with
    /// <c>new JsonSerializerOptions(PaddleBillingJsonOptions.Default)</c>.
    /// </summary>
    public static JsonSerializerOptions Default { get; } = Create();

    private static JsonSerializerOptions Create()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
        };

        options.Converters.Add(new OptionalJsonConverterFactory());

        // Shared by every request and response, so callers must not be able to change how the SDK reads or writes.
        options.MakeReadOnly();
        return options;
    }
}
