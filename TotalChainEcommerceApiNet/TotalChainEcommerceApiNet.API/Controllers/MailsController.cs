using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Infrastructure.Services;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MailsController : ControllerBase
{
    private readonly IEmailQueueService _emailQueueService;

    public MailsController(IEmailQueueService emailQueueService)
    {
        _emailQueueService = emailQueueService;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<ApiResponseDTO<MailListDTO>>> GetAll()
    {
        var userEmail = User.Identity?.Name ?? "";

        var emails = User.IsInRole("Admin")
            ? await _emailQueueService.GetAllEmailQueues()
            : await _emailQueueService.GetByRecipientEmailAsync(userEmail);

        var result = new MailListDTO
        {
            MailMessages = emails.ToMailDTO(),
        };

        return Ok(ApiResponseDTO<MailListDTO>.Ok(result));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ApiResponseDTO<object>>> Send([FromBody] SendMailDTO dto)
    {
        var createDto = new CreateEmailQueueDTO
        {
            ToEmail = dto.ToEmail,
            Subject = dto.Subject,
            Body = dto.Body,
            EmailType = "Manual",
            ScheduledSendTime = DateTime.UtcNow,
            OrderId = dto.OrderId,
            Metadata = dto.Metadata
        };

        await _emailQueueService.CreateEmailQueue(createDto);
        return Ok(ApiResponseDTO<object>.Ok(null!, "Email queued successfully."));
    }
}
