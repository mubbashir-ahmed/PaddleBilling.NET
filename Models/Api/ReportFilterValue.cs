using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>
/// Value of a report filter. Paddle accepts a single string (for example a date for <c>updated_at</c>)
/// or a list of strings (for example several statuses).
/// </summary>
/// <remarks>
/// Assign a <see cref="string"/> or a <see cref="string"/> array directly; both convert implicitly.
/// </remarks>
[JsonConverter(typeof(ReportFilterValueJsonConverter))]
public sealed class ReportFilterValue
{
    private ReportFilterValue(string? single, IReadOnlyList<string>? list)
    {
        Single = single;
        List = list;
    }

    /// <summary>The value when Paddle sent, or you set, a single string. Otherwise <c>null</c>.</summary>
    public string? Single { get; }

    /// <summary>The values when Paddle sent, or you set, a list. Otherwise <c>null</c>.</summary>
    public IReadOnlyList<string>? List { get; }

    /// <summary>Every value as a list: <see cref="List"/>, or <see cref="Single"/> as a one-item list.</summary>
    public IReadOnlyList<string> Values => List ?? (Single is null ? Array.Empty<string>() : new[] { Single });

    /// <summary>Creates a single-string value.</summary>
    public static ReportFilterValue FromString(string value)
        => new(value ?? throw new ArgumentNullException(nameof(value)), null);

    /// <summary>Creates a list value.</summary>
    public static ReportFilterValue FromList(IEnumerable<string> values)
        => new(null, (values ?? throw new ArgumentNullException(nameof(values))).ToArray());

    /// <summary>Creates a single-string value.</summary>
    public static implicit operator ReportFilterValue(string value) => FromString(value);

    /// <summary>Creates a list value.</summary>
    public static implicit operator ReportFilterValue(string[] values) => FromList(values);

    /// <inheritdoc />
    public override string ToString() => Single ?? string.Join(",", Values);
}

/// <summary>Reads and writes <see cref="ReportFilterValue"/> as a JSON string or array of strings.</summary>
public sealed class ReportFilterValueJsonConverter : JsonConverter<ReportFilterValue>
{
    /// <inheritdoc />
    public override ReportFilterValue? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.String:
                return ReportFilterValue.FromString(reader.GetString()!);
            case JsonTokenType.StartArray:
                var values = new List<string>();
                while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                {
                    if (reader.TokenType != JsonTokenType.String)
                    {
                        throw new JsonException($"Expected strings in a report filter value, but found {reader.TokenType}.");
                    }

                    values.Add(reader.GetString()!);
                }

                return ReportFilterValue.FromList(values);
            default:
                throw new JsonException($"Expected a string or an array for a report filter value, but found {reader.TokenType}.");
        }
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, ReportFilterValue value, JsonSerializerOptions options)
    {
        if (value.List is null)
        {
            writer.WriteStringValue(value.Single);
            return;
        }

        writer.WriteStartArray();
        foreach (var item in value.List)
        {
            writer.WriteStringValue(item);
        }

        writer.WriteEndArray();
    }
}
