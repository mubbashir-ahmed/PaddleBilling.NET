using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Serialization;

/// <summary>
/// Reads and writes a Paddle enum using its <see cref="JsonStringEnumMemberNameAttribute"/> wire values.
/// </summary>
/// <remarks>
/// <para>
/// Paddle adds enum values (currencies, payment methods, event types, error codes, and so on) without
/// a new API version. A strict converter would fail the whole response, or a verified webhook, the first
/// time one arrived. This converter maps any wire value it does not recognize to the enum's
/// <c>Unrecognized</c> member instead.
/// </para>
/// <para>
/// <c>Unrecognized</c> has no wire value, so writing it throws a <see cref="JsonException"/> rather than
/// sending Paddle a value it would reject.
/// </para>
/// </remarks>
/// <typeparam name="TEnum">The enum type.</typeparam>
public sealed class PaddleBillingEnumConverter<TEnum> : JsonConverter<TEnum>
    where TEnum : struct, Enum
{
    /// <summary>The member every unknown wire value maps to.</summary>
    public const string UnrecognizedMemberName = "Unrecognized";

    private static readonly Dictionary<string, TEnum> FromWire = new(StringComparer.Ordinal);
    private static readonly Dictionary<TEnum, string> ToWire = new();
    private static readonly TEnum? Fallback;

    static PaddleBillingEnumConverter()
    {
        foreach (var field in typeof(TEnum).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            var value = (TEnum)field.GetValue(null)!;
            var wire = field.GetCustomAttribute<JsonStringEnumMemberNameAttribute>()?.Name;

            if (wire is null && field.Name == UnrecognizedMemberName)
            {
                Fallback = value;
                continue;
            }

            wire ??= field.Name;
            FromWire[wire] = value;
            ToWire[value] = wire;
        }
    }

    /// <inheritdoc />
    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException(
                $"Expected a JSON string for {typeof(TEnum).Name}, but found {reader.TokenType}.");
        }

        return Parse(reader.GetString()!);
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
        => writer.WriteStringValue(Format(value));

    /// <inheritdoc />
    public override TEnum ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => Parse(reader.GetString()!);

    /// <inheritdoc />
    public override void WriteAsPropertyName(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
        => writer.WritePropertyName(Format(value));

    private static TEnum Parse(string wire)
    {
        if (FromWire.TryGetValue(wire, out var value))
        {
            return value;
        }

        if (Fallback is { } fallback)
        {
            return fallback;
        }

        throw new JsonException($"'{wire}' is not a known {typeof(TEnum).Name} value.");
    }

    private static string Format(TEnum value)
    {
        if (ToWire.TryGetValue(value, out var wire))
        {
            return wire;
        }

        throw new JsonException(
            $"{typeof(TEnum).Name}.{value} has no Paddle wire value and cannot be sent. " +
            $"'{UnrecognizedMemberName}' only marks a value Paddle returned that this SDK version does not know.");
    }
}
