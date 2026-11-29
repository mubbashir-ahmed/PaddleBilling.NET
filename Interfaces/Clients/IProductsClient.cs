using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Returns a paginated list of products. Use the query parameters to page through results. By default, Paddle returns products that are active. Use the status query parameter to return products that are archived. Use the include parameter to include related price entities in the response.</summary>
public interface IProductsClient : IApiClient
{
    /// <summary>List products. <c>GET /products</c>.</summary>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<ProductIncludes>> ListAsync(ListProductsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Create a product. <c>POST /products</c>.</summary>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Product>> CreateAsync(ProductCreate body, CancellationToken cancellationToken = default);

    /// <summary>Get a product. <c>GET /products/{product_id}</c>.</summary>
    /// <param name="productId">Paddle ID of the product entity to work with..</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<ProductIncludes>> GetAsync(string productId, GetProductQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Update a product. <c>PATCH /products/{product_id}</c>.</summary>
    /// <param name="productId">Paddle ID of the product entity to work with..</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<Product>> UpdateAsync(string productId, ProductUpdate body, CancellationToken cancellationToken = default);
}
