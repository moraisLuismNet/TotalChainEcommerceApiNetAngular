using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(IgnoreApi = true)]
public class EmailQueueController : ControllerBase
{
    private readonly IEmailQueueService _emailQueueService;

    public EmailQueueController(IEmailQueueService emailQueueService)
    {
        _emailQueueService = emailQueueService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<EmailQueueDTO>>>> GetAll()
    {
        var queues = await _emailQueueService.GetAllEmailQueues();
        return Ok(new ApiResponse<IEnumerable<EmailQueueDTO>> { Success = true, Data = queues, StatusCode = 200 });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<EmailQueueDTO>>> GetById(int id)
    {
        var queue = await _emailQueueService.GetEmailQueue(id);
        if (queue == null)
            return NotFound(new ApiResponse<EmailQueueDTO> { Success = false, Message = "Email queue entry not found", StatusCode = 404 });
        return Ok(new ApiResponse<EmailQueueDTO> { Success = true, Data = queue, StatusCode = 200 });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<EmailQueueDTO>>> Create([FromBody] CreateEmailQueueDTO dto)
    {
        var queue = await _emailQueueService.CreateEmailQueue(dto);
        return CreatedAtAction(nameof(GetById), new { id = queue.EmailQueueId }, new ApiResponse<EmailQueueDTO> { Success = true, Data = queue, StatusCode = 201 });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Update(int id, [FromBody] UpdateEmailQueueDTO dto)
    {
        await _emailQueueService.UpdateEmailQueue(id, dto);
        return Ok(new ApiResponse<object> { Success = true, Message = "Email queue updated successfully", StatusCode = 200 });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _emailQueueService.DeleteEmailQueue(id);
        return Ok(new ApiResponse<object> { Success = true, Message = "Email queue entry deleted successfully", StatusCode = 200 });
    }
}
