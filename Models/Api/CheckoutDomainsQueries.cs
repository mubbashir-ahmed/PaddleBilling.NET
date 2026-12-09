using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /checkout-domains</c>.</summary>
/// <remarks>
/// <para><see cref="PaddleBillingListQuery.OrderBy"/>: Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: id, created_at, and updated_at.</para>
/// <para><see cref="PaddleBillingListQuery.PerPage"/>: Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</para>
/// </remarks>
public sealed class ListCheckoutDomainsQuery : PaddleBillingListQuery
{
    /// <summary>Return only the IDs specified. Use a comma-separated list to get multiple entities.</summary>
    public IReadOnlyList<string>? Id { get; set; }

    /// <summary>Filter results to include the specified fully qualified domain name (FQDN), its ancestors, and any of its subdomains. For example, if you provide app.example.com, the results include app.example.com, example.com and any subdomains such as cool.app.example.com.</summary>
    public string? Domain { get; set; }

    /// <summary>Return entities that match the specified status. Use a comma-separated list to specify multiple status values.</summary>
    public IReadOnlyList<CheckoutDomainApprovalStatus>? Status { get; set; }

    /// <inheritdoc />
    protected override void WriteFilters(QueryStringBuilder builder)
    {
        builder.AddList("id", Id);
        builder.Add("domain", Domain);
        builder.AddEnumList("status", Status);
    }
}
