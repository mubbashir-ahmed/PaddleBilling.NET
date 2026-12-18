using System.Security.Cryptography;
using System.Text;
using PaddleBilling.NET.Configurations;
using PaddleBilling.NET.Interfaces.Services;
using PaddleBilling.NET.Models.Webhooks;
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
        => Verify(rawBody, signatureHeader, out _);

    /// <inheritdoc />
    public bool Verify(ReadOnlySpan<byte> rawBody, string signatureHeader)
        => Verify(rawBody, signatureHeader, out _);

    /// <inheritdoc />
    public bool Verify(string rawBody, string signatureHeader, out WebhookVerificationFailure failure)
    {
        if (rawBody is null)
        {
            throw new ArgumentNullException(nameof(rawBody));
        }

        return Verify(Encoding.UTF8.GetBytes(rawBody), signatureHeader, out failure);
    }

    /// <inheritdoc />
    public bool Verify(ReadOnlySpan<byte> rawBody, string signatureHeader, out WebhookVerificationFailure failure)
    {
        // A missing secret is a configuration error, so report it even when the header is also bad.
        var options = _options.CurrentValue;
        var secrets = options.GetWebhookSecrets();
        if (secrets.Count == 0)
        {
            throw new InvalidOperationException(
                $"{nameof(PaddleBillingOptions.WebhookSecret)} or {nameof(PaddleBillingOptions.WebhookSecrets)} must be configured before webhook signatures can be verified.");
        }

        if (string.IsNullOrWhiteSpace(signatureHeader))
        {
            failure = WebhookVerificationFailure.MissingHeader;
            return false;
        }

        if (!TryParseSignature(signatureHeader, out var timestamp, out var unixSeconds, out var signatures))
        {
            failure = WebhookVerificationFailure.MalformedHeader;
            return false;
        }

        // Compare against both bounds separately: subtracting an attacker-chosen value could overflow.
        // Round up so a fractional tolerance never shrinks to a whole second less.
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var tolerance = (long)Math.Ceiling(options.WebhookTolerance.TotalSeconds);
        if (unixSeconds < now - tolerance || unixSeconds > now + tolerance)
        {
            failure = WebhookVerificationFailure.TimestampOutOfRange;
            return false;
        }

        var prefix = Encoding.UTF8.GetBytes(timestamp + ":");
        var signed = new byte[prefix.Length + rawBody.Length];
        Buffer.BlockCopy(prefix, 0, signed, 0, prefix.Length);
        rawBody.CopyTo(signed.AsSpan(prefix.Length));

        foreach (var secret in secrets)
        {
            var expected = Hash(secret, signed);
            foreach (var signature in signatures)
            {
                if (FixedTimeEquals(expected, signature))
                {
                    failure = WebhookVerificationFailure.None;
                    return true;
                }
            }
        }

        failure = WebhookVerificationFailure.SignatureMismatch;
        return false;
    }

    private static byte[] Hash(string secret, byte[] signed)
    {
#if NET8_0_OR_GREATER
        var expected = new byte[32];
        HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), signed, expected);
        return expected;
#else
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        return hmac.ComputeHash(signed);
#endif
    }

    private static bool TryParseSignature(string header, out string timestamp, out long unixSeconds, out List<byte[]> signatures)
    {
        timestamp = string.Empty;
        unixSeconds = 0;
        signatures = new List<byte[]>();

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
            else if (key.Equals("h1", StringComparison.OrdinalIgnoreCase) && TryParseHex(value, out var signature))
            {
                signatures.Add(signature);
            }
        }

        return timestamp.Length > 0
            && long.TryParse(timestamp, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out unixSeconds)
            && signatures.Count > 0;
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
        if (value.Length == 0 || value.Length % 2 != 0)
        {
            return false;
        }

        // Strict: only 0-9, a-f and A-F. byte.TryParse with HexNumber also accepts whitespace around each pair.
        var buffer = new byte[value.Length / 2];
        for (var i = 0; i < buffer.Length; i++)
        {
            var high = Nibble(value[i * 2]);
            var low = Nibble(value[(i * 2) + 1]);
            if ((high | low) < 0)
            {
                return false;
            }

            buffer[i] = (byte)((high << 4) | low);
        }

        bytes = buffer;
        return true;
    }

    private static int Nibble(char c) =>
        c >= '0' && c <= '9' ? c - '0' :
        c >= 'a' && c <= 'f' ? c - 'a' + 10 :
        c >= 'A' && c <= 'F' ? c - 'A' + 10 :
        -1;
}
