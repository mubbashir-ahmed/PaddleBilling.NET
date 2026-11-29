namespace PaddleBilling.NET.Models;

/// <summary>IpAddressResponseData.</summary>
public sealed class IpAddressResponseData
{
    /// <summary>List of Paddle IPv4 CIDRs.</summary>
    public IReadOnlyList<string>? Ipv4Cidrs { get; set; }
}
