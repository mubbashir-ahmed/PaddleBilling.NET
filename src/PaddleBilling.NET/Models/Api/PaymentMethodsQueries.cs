using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /customers/{customer_id}/payment-methods</c>.</summary>
/// <remarks>
/// <para><see cref="PaddleBillingListQuery.OrderBy"/>: Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: id.</para>
/// <para><see cref="PaddleBillingListQuery.PerPage"/>: Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</para>
/// </remarks>
public sealed class ListCustomerPaymentMethodsQuery : PaddleBillingListQuery
{
    /// <summary>Return entities related to the specified address. Use a comma-separated list to specify multiple address IDs.</summary>
    public IReadOnlyList<string>? AddressId { get; set; }

    /// <summary>Return entities that support being presented at checkout (true) or not (false).</summary>
    public bool? SupportsCheckout { get; set; }

    /// <inheritdoc />
    protected override void WriteFilters(QueryStringBuilder builder)
    {
        builder.AddList("address_id", AddressId);
        builder.Add("supports_checkout", SupportsCheckout);
    }
}
