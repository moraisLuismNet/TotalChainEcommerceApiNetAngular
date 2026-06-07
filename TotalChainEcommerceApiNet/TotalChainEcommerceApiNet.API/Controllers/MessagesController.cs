using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Services;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;
    private readonly IOpenWASessionService _sessionService;
    private readonly IConfiguration _configuration;

    public MessagesController(
        IUnitOfWork unitOfWork,
        INotificationService notificationService,
        IOpenWASessionService sessionService,
        IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
        _sessionService = sessionService;
        _configuration = configuration;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<ApiResponseDTO<MessageListDTO>>> GetAll()
    {
        var userEmail = User.Identity?.Name ?? "";

        var messages = User.IsInRole("Admin")
            ? await _unitOfWork.NotificationQueues.GetAllAsync()
            : await _unitOfWork.NotificationQueues.GetByUserEmailAsync(userEmail);

        var result = new MessageListDTO
        {
            WhatsAppMessages = messages.ToDTO(),
        };

        return Ok(ApiResponseDTO<MessageListDTO>.Ok(result));
    }

    [HttpGet("whatsapp")]
    [Authorize]
    public async Task<ActionResult<ApiResponseDTO<IEnumerable<WhatsAppMessageDTO>>>> GetWhatsApp()
    {
        var userEmail = User.Identity?.Name ?? "";

        var messages = User.IsInRole("Admin")
            ? await _unitOfWork.NotificationQueues.GetAllAsync()
            : await _unitOfWork.NotificationQueues.GetByUserEmailAsync(userEmail);

        return Ok(ApiResponseDTO<IEnumerable<WhatsAppMessageDTO>>.Ok(messages.ToDTO()));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponseDTO<object>>> Send([FromBody] SendMessageDTO dto)
    {
        await _notificationService.ScheduleDeliveryNotificationAsync(dto.OrderId, dto.PhoneNumber, dto.CustomerName);
        return Ok(ApiResponseDTO<object>.Ok(null!, "Message scheduled. It will be sent in approximately 10 minutes."));
    }

    [HttpGet("session-status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponseDTO<SessionStatusResponse>>> GetSessionStatus()
    {
        var sessionName = _configuration["OpenWA:SessionId"] ?? "delivery-session";
        var status = await _sessionService.GetSessionStatusAsync(sessionName);
        if (status == null)
        {
            return Ok(ApiResponseDTO<SessionStatusResponse>.Ok(new SessionStatusResponse { Status = "unknown" }));
        }
        return Ok(ApiResponseDTO<SessionStatusResponse>.Ok(new SessionStatusResponse
        {
            Status = status.Status,
            Phone = status.Phone
        }));
    }

    [HttpPost("link")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponseDTO<LinkWhatsAppResponse>>> Link()
    {
        var sessionName = _configuration["OpenWA:SessionId"] ?? "delivery-session";
        var result = await _sessionService.CreateSessionAsync(sessionName);

        if (!result.Success)
        {
            return Ok(ApiResponseDTO<LinkWhatsAppResponse>.Ok(new LinkWhatsAppResponse
            {
                Status = "error",
                QrImage = null,
                Phone = null
            }, result.ErrorMessage));
        }

        if (string.IsNullOrEmpty(result.QrImage))
        {
            // Session might already be ready, check status
            var status = await _sessionService.GetSessionStatusAsync(sessionName);
            return Ok(ApiResponseDTO<LinkWhatsAppResponse>.Ok(new LinkWhatsAppResponse
            {
                Status = status?.Status ?? "unknown",
                Phone = status?.Phone
            }));
        }

        return Ok(ApiResponseDTO<LinkWhatsAppResponse>.Ok(new LinkWhatsAppResponse
        {
            Status = "scan",
            QrImage = result.QrImage,
            Phone = null
        }));
    }
}
