using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>CollectionModeQuery.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<CollectionModeQuery>))]
public enum CollectionModeQuery
{
    /// <summary>Return entities where payment is collected automatically using a checkout or saved payment method.</summary>
    [JsonStringEnumMemberName("automatic")]
    Automatic,

    /// <summary>Return entities where payment is collected manually. Customers are sent an invoice with payment terms and can make a payment offline or using a checkout.</summary>
    [JsonStringEnumMemberName("manual")]
    Manual,
}
