using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Creates a customer portal session for a customer. The customer portal is a secure, Paddle-hosted site that allows customers to manage their own subscriptions, payments, and account information without you having to build custom billing screens. Customers can: * View transaction history * Download invoices * Update payment methods * Manage their subscriptions including making changes or cancellations * Revise details on completed transactions You can create a customer portal session to generate…</summary>
public interface ICustomerPortalsClient : IApiClient
{
    /// <summary>Create a customer portal session. <c>POST /customers/{customer_id}/portal-sessions</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with..</param>
    /// <param name="body">Request body.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CustomerPortalSession>> CreateSessionAsync(string customerId, CustomerPortalSessionCreate body, CancellationToken cancellationToken = default);
}
