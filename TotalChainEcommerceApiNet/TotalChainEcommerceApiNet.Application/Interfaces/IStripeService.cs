using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IStripeService
{
    Task<CheckoutSessionResponseDTO> CreateCheckoutSessionAsync(CreateCheckoutSessionDTO request);
    Task<bool> HandleWebhookAsync(string json, string stripeSignature);
    Task<int?> ConfirmPaymentAsync(string sessionId);
}
