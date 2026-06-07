using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Models;

namespace TotalChainEcommerceApiNet.Infrastructure.Services;

public class StripeService : IStripeService
{
    private readonly StripeSettings _settings;
    private readonly ILogger<StripeService> _logger;

    public StripeService(IOptions<StripeSettings> settings, ILogger<StripeService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
        StripeConfiguration.ApiKey = _settings.SecretKey;
    }

    public async Task<CheckoutSessionResponseDTO> CreateCheckoutSessionAsync(CreateCheckoutSessionDTO request)
    {
        var options = new SessionCreateOptions
        {
            Locale = "en",
            PaymentMethodTypes = ["card"],
            LineItems =
            [
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = request.Currency,
                        UnitAmountDecimal = request.Amount * 100,
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = $"Order #{request.OrderId}",
                        },
                    },
                    Quantity = 1,
                }
            ],
            Mode = "payment",
            SuccessUrl = _settings.SuccessUrl + "?session_id={CHECKOUT_SESSION_ID}",
            CancelUrl = _settings.CancelUrl + "?orderId=" + request.OrderId,
            Metadata = new Dictionary<string, string>
            {
                { "order_id", request.OrderId.ToString() }
            },
        };

        var service = new SessionService();
        var session = await service.CreateAsync(options);

        return new CheckoutSessionResponseDTO
        {
            SessionId = session.Id,
            SessionUrl = session.Url,
            PublishableKey = _settings.PublishableKey
        };
    }

    public async Task<int?> ConfirmPaymentAsync(string sessionId)
    {
        var service = new SessionService();
        var session = await service.GetAsync(sessionId);

        var isPaid = session.PaymentStatus == "paid" || session.Status == "complete";
        if (!isPaid)
        {
            _logger.LogWarning("Stripe session {SessionId} not paid: PaymentStatus={PaymentStatus}, Status={Status}",
                sessionId, session.PaymentStatus, session.Status);
            return null;
        }

        if (session.Metadata.TryGetValue("order_id", out var orderIdStr) && int.TryParse(orderIdStr, out var orderId))
            return orderId;

        _logger.LogWarning("Stripe session {SessionId} has no order_id metadata", sessionId);
        return null;
    }

    public async Task<bool> HandleWebhookAsync(string json, string stripeSignature)
    {
        var endpointSecret = _settings.SecretKey;

        try
        {
            var evt = EventUtility.ConstructEvent(json, stripeSignature, endpointSecret);

            if (evt.Type == EventTypes.CheckoutSessionCompleted)
            {
                var session = evt.Data.Object as Stripe.Checkout.Session;

                return await Task.FromResult(session?.PaymentStatus == "paid");
            }
        }
        catch (StripeException)
        {
            return false;
        }

        return await Task.FromResult(false);
    }
}
