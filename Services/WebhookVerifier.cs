using System.Security.Cryptography;
using System.Text;
using PaddleBilling.NET.Configurations;
using PaddleBilling.NET.Interfaces.Services;
using Microsoft.Extensions.Options;

namespace PaddleBilling.NET.Services;

/// <inheritdoc cref="IWebhookVerifier"/>
public sealed class WebhookVerifier : IWebhookVerifier
{
    private readonly IOptionsMonitor<PaddleBillingOptions> _options;

    /// <summary>Initializes a new instance of the <see cref="WebhookVerifier"/> class.</summary>
    public WebhookVerifier(IOptionsMonitor<PaddleBillingOptions> options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <inheritdoc />
    public bool Verify(string rawBody, string signatureHeader)
    {
        if (rawBody is null)
        {
            throw new ArgumentNullException(nameof(rawBody));
        }

        return Verify(Encoding.UTF8.GetBytes(rawBody), signatureHeader);
    }

    /// <inheritdoc />
    public bool Verify(ReadOnlySpan<byte> rawBody, string signatureHeader)
    {
        if (string.IsNullOrWhiteSpace(signatureHeader))
        {
            return false;
        }

        if (!TryParseSignature(signatureHeader, out var timestamp, out var signatures))
        {
            return false;
        }

        var options = _options.CurrentValue;
        var secret = options.WebhookSecret;
        if (string.IsNullOrWhiteSpace(secret))
        {
            throw new InvalidOperationException(
                $"{nameof(PaddleBillingOptions.WebhookSecret)} must be configured before webhook signatures can be verified.");
        }

        if (!long.TryParse(timestamp, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var unixSeconds))
        {
            return false;
        }

        // Compare against both bounds separately: subtracting an attacker-chosen value could overflow.
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var tolerance = (long)options.WebhookTolerance.TotalSeconds;
        if (unixSeconds < now - tolerance || unixSeconds > now + tolerance)
        {
            return false;
        }

        var prefix = Encoding.UTF8.GetBytes(timestamp + ":");
        var signed = new byte[prefix.Length + rawBody.Length];
        Buffer.BlockCopy(prefix, 0, signed, 0, prefix.Length);
        rawBody.CopyTo(signed.AsSpan(prefix.Length));

        byte[] expected;
#if NET8_0_OR_GREATER
        expected = new byte[32];
        HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), signed, expected);
#else
        using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret)))
        {
            expected = hmac.ComputeHash(signed);
        }
#endif

        foreach (var signature in signatures)
        {
            if (TryParseHex(signature, out var provided) && FixedTimeEquals(expected, provided))
            {
                return true;
            }
        }

        return false;
    }

    private static bool TryParseSignature(string header, out string timestamp, out List<string> signatures)
    {
        timestamp = string.Empty;
        signatures = new List<string>();

        var parts = header.Split(';');
        foreach (var part in parts)
        {
            var separator = part.IndexOf('=');
            if (separator <= 0)
            {
                continue;
            }

            var key = part.Substring(0, separator).Trim();
            var value = part.Substring(separator + 1).Trim();
            if (key.Equals("ts", StringComparison.OrdinalIgnoreCase))
            {
                timestamp = value;
            }
            else if (key.Equals("h1", StringComparison.OrdinalIgnoreCase) && value.Length > 0)
            {
                signatures.Add(value);
            }
        }

        return timestamp.Length > 0 && signatures.Count > 0;
    }

    private static bool FixedTimeEquals(byte[] left, byte[] right)
    {
        if (left.Length != right.Length)
        {
            return false;
        }

#if NET8_0_OR_GREATER
        return CryptographicOperations.FixedTimeEquals(left, right);
#else
        var accum = 0;
        for (var i = 0; i < left.Length; i++)
        {
            accum |= left[i] ^ right[i];
        }

        return accum == 0;
#endif
    }

    private static bool TryParseHex(string value, out byte[] bytes)
    {
        bytes = Array.Empty<byte>();
        if (value.Length % 2 != 0)
        {
            return false;
        }

        var buffer = new byte[value.Length / 2];
        for (var i = 0; i < buffer.Length; i++)
        {
            if (!byte.TryParse(
                    value.Substring(i * 2, 2),
                    System.Globalization.NumberStyles.HexNumber,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out buffer[i]))
            {
                return false;
            }
        }

        bytes = buffer;
        return true;
    }
}
