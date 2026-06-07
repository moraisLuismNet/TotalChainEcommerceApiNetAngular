using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IStripeService _stripeService;
    private readonly IOrderService _orderService;
    private readonly IEmailService _emailService;
    private readonly INotificationService _notificationService;
    private readonly IUserService _userService;
    private readonly IShipmentService _shipmentService;
    private readonly ILogger<PaymentController> _logger;

    public PaymentController(IStripeService stripeService, IOrderService orderService, IEmailService emailService, INotificationService notificationService, IUserService userService, IShipmentService shipmentService, ILogger<PaymentController> logger)
    {
        _stripeService = stripeService;
        _orderService = orderService;
        _emailService = emailService;
        _notificationService = notificationService;
        _userService = userService;
        _shipmentService = shipmentService;
        _logger = logger;
    }

    [HttpPost("create-checkout-session")]
    public async Task<ActionResult<ApiResponse<CheckoutSessionResponseDTO>>> CreateCheckoutSession([FromBody] CreateCheckoutSessionDTO dto)
    {
        var session = await _stripeService.CreateCheckoutSessionAsync(dto);
        return Ok(new ApiResponse<CheckoutSessionResponseDTO> { Success = true, Data = session, StatusCode = 200 });
    }

    [HttpPost("confirm")]
    public async Task<ActionResult<ApiResponse<object>>> ConfirmPayment([FromBody] ConfirmPaymentDTO dto)
    {
        int? orderId;
        try
        {
            orderId = await _stripeService.ConfirmPaymentAsync(dto.SessionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error confirming Stripe session {SessionId}", dto.SessionId);
            return BadRequest(new ApiResponse<object> { Success = false, Message = "Payment verification failed", StatusCode = 400 });
        }

        if (orderId == null)
            return BadRequest(new ApiResponse<object> { Success = false, Message = "Payment not confirmed", StatusCode = 400 });

        try
        {
            await _orderService.CompleteOrderPayment(orderId.Value);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to complete payment for order {OrderId}", orderId.Value);
        }

        var order = await _orderService.GetById(orderId.Value);
        var user = await _userService.GetUserByEmail(order.UserEmail);
        try
        {
            var itemsHtml = string.Concat(order.OrderDetails.Select((d, i) => $@"
<tr>
  <td style=""padding:8px;border-bottom:1px solid #e0e0e0;text-align:center;"">{i + 1}</td>
  <td style=""padding:8px;border-bottom:1px solid #e0e0e0;"">{d.ProductName}</td>
  <td style=""padding:8px;border-bottom:1px solid #e0e0e0;text-align:center;"">{d.Amount}</td>
  <td style=""padding:8px;border-bottom:1px solid #e0e0e0;text-align:right;"">{d.Price:C}</td>
  <td style=""padding:8px;border-bottom:1px solid #e0e0e0;text-align:right;"">{d.Total:C}</td>
</tr>"));
        var customerName = user?.Name ?? order.UserEmail.Split('@')[0];
        var body = $@"
<!DOCTYPE html>
<html>
<head><meta charset=""UTF-8""></head>
<body style=""margin:0;padding:0;background:#f5f5f5;font-family:'Segoe UI',Arial,sans-serif;"">
  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background:#f5f5f5;padding:30px 0;"">
    <tr><td align=""center"">
      <table width=""650"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff;border-radius:8px;box-shadow:0 2px 8px rgba(0,0,0,0.08);"">
        <tr>
          <td style=""padding:30px 40px 20px;border-bottom:3px solid #2563eb;"">
            <table width=""100%"" cellpadding=""0"" cellspacing=""0"">
              <tr>
                <td style=""font-size:24px;font-weight:700;color:#2563eb;"">TotalChain</td>
                <td style=""text-align:right;font-size:12px;color:#6b7280;"">
                  <strong style=""font-size:18px;color:#1f2937;"">INVOICE</strong><br />
                  #{order.IdOrder}
                </td>
              </tr>
            </table>
          </td>
        </tr>
        <tr><td style=""padding:20px 40px;"">
          <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""font-size:13px;color:#374151;"">
            <tr>
              <td style=""width:50%;vertical-align:top;"">
                <strong style=""color:#2563eb;font-size:11px;text-transform:uppercase;letter-spacing:0.5px;"">Bill To</strong><br />
                {customerName}<br />
                {order.UserEmail}<br />
                {(string.IsNullOrEmpty(user?.Address) ? "" : user.Address + "<br />")}
              </td>
              <td style=""width:50%;vertical-align:top;text-align:right;"">
                <strong style=""color:#2563eb;font-size:11px;text-transform:uppercase;letter-spacing:0.5px;"">Invoice Details</strong><br />
                Date: {order.OrderDate:dd/MM/yyyy}<br />
                Payment: {order.PaymentMethod}<br />
                Status: <span style=""color:#16a34a;font-weight:600;"">Paid</span>
              </td>
            </tr>
          </table>
        </td></tr>
        <tr><td style=""padding:0 40px;"">
          <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""font-size:13px;border-collapse:collapse;"">
            <thead>
              <tr style=""background:#f8fafc;color:#6b7280;font-size:11px;text-transform:uppercase;letter-spacing:0.5px;"">
                <th style=""padding:10px 8px;text-align:center;width:40px;"">#</th>
                <th style=""padding:10px 8px;text-align:left;"">Product</th>
                <th style=""padding:10px 8px;text-align:center;width:60px;"">Qty</th>
                <th style=""padding:10px 8px;text-align:right;width:90px;"">Price</th>
                <th style=""padding:10px 8px;text-align:right;width:90px;"">Total</th>
              </tr>
            </thead>
            <tbody>{itemsHtml}</tbody>
            <tfoot>
              <tr>
                <td colspan=""4"" style=""padding:10px 8px;text-align:right;font-weight:600;border-top:2px solid #2563eb;"">Total</td>
                <td style=""padding:10px 8px;text-align:right;font-weight:700;font-size:16px;color:#2563eb;border-top:2px solid #2563eb;"">{order.Total:C}</td>
              </tr>
            </tfoot>
          </table>
        </td></tr>
        <tr><td style=""padding:20px 40px 30px;text-align:center;font-size:12px;color:#9ca3af;border-top:1px solid #e5e7eb;"">
          TotalChain &bull; Avda. Jos&eacute; Garate, 11, Alcal&aacute; de Henares<br />
          Thank you for your purchase!
        </td></tr>
      </table>
    </td></tr>
  </table>
</body>
</html>";
            await _emailService.SendEmailAsync(order.UserEmail, $"Order Confirmed #{order.IdOrder}", body, "OrderConfirmation", order.IdOrder);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send order confirmation email for order {OrderId}", order.IdOrder);
        }

        try
        {
            if (user?.PhoneNumber != null)
            {
                var customerName = user.Name ?? order.UserEmail.Split('@')[0];
                await _notificationService.ScheduleDeliveryNotificationAsync(order.IdOrder, user.PhoneNumber, customerName);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to schedule WhatsApp notification for order {OrderId}", order.IdOrder);
        }

        try
        {
            var destination = user?.Address ?? "Dirección no especificada";
            await _shipmentService.CreateShipment(order.IdOrder, order.UserEmail, destination);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to create shipment for order {OrderId}", order.IdOrder);
        }

        return Ok(new ApiResponse<object> { Success = true, Data = new { message = "Payment confirmed successfully", orderId }, StatusCode = 200 });
    }

    [HttpPost("webhook")]
    public async Task<ActionResult<ApiResponse<object>>> HandleWebhook()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        var signature = Request.Headers["Stripe-Signature"].FirstOrDefault() ?? "";

        var result = await _stripeService.HandleWebhookAsync(json, signature);
        if (!result)
            return BadRequest(new ApiResponse<object> { Success = false, Message = "Webhook processing failed", StatusCode = 400 });

        return Ok(new ApiResponse<object> { Success = true, Message = "Webhook received", StatusCode = 200 });
    }
}
