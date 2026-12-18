namespace PaddleBilling.NET.Models;

/// <summary>IP addresses Paddle sends webhooks from.</summary>
public sealed class IpAddressResponseData
{
    /// <summary>List of Paddle IPv4 CIDRs.</summary>
    public IReadOnlyList<string>? Ipv4Cidrs { get; set; }
}
