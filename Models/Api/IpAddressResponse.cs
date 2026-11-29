namespace PaddleBilling.NET.Models;

/// <summary>IpAddressResponse.</summary>
public sealed class IpAddressResponse
{
    /// <summary>data</summary>
    public IpAddressResponseData? Data { get; set; }

    /// <summary>Information about this response.</summary>
    public Meta? Meta { get; set; }
}
