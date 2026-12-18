using System.Text.Json;
using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Serialization;

/// <summary>
/// Distinguishes an omitted JSON property from one that was explicitly set, including set to <c>null</c>.
/// Leave the property <c>null</c> to omit it. Assign <see cref="Null"/> to send JSON <c>null</c>
/// (used by Paddle to clear a field on update). Assign a value, or rely on the implicit conversion, to send that value.
/// </summary>
/// <typeparam name="T">The JSON value type.</typeparam>
[JsonConverter(typeof(OptionalJsonConverterFactory))]
public sealed class Optional<T>
{
    private Optional(T? value, bool isNull)
    {
        Value = value;
        IsNull = isNull;
    }

    /// <summary>The value to write, when <see cref="IsNull"/> is <c>false</c>.</summary>
    public T? Value { get; }

    /// <summary><c>true</c> when the property should be written as JSON <c>null</c>.</summary>
    public bool IsNull { get; }

    /// <summary>Writes JSON <c>null</c> for this property.</summary>
    public static Optional<T> Null { get; } = new(default, true);

    /// <summary>Creates an optional that writes <paramref name="value"/>.</summary>
    public static implicit operator Optional<T>(T value) => new(value, false);
}

/// <summary>Selects <see cref="OptionalJsonConverter{T}"/> for every <see cref="Optional{T}"/>.</summary>
public sealed class OptionalJsonConverterFactory : JsonConverterFactory
{
    /// <inheritdoc />
    public override bool CanConvert(Type typeToConvert)
        => typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(Optional<>);

    /// <inheritdoc />
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var argument = typeToConvert.GetGenericArguments()[0];
        var converterType = typeof(OptionalJsonConverter<>).MakeGenericType(argument);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }
}

/// <summary>Writes <see cref="Optional{T}"/> as either a JSON value or JSON <c>null</c>.</summary>
/// <typeparam name="T">The JSON value type.</typeparam>
public sealed class OptionalJsonConverter<T> : JsonConverter<Optional<T>>
{
    /// <summary>JSON <c>null</c> is a real value for <see cref="Optional{T}"/>, distinct from an omitted property.</summary>
    public override bool HandleNull => true;

    /// <inheritdoc />
    public override Optional<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return Optional<T>.Null;
        }

        var value = JsonSerializer.Deserialize<T>(ref reader, options);
        return value!;
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Optional<T> value, JsonSerializerOptions options)
    {
        if (value is null || value.IsNull)
        {
            writer.WriteNullValue();
            return;
        }

        JsonSerializer.Serialize(writer, value.Value, options);
    }
}
