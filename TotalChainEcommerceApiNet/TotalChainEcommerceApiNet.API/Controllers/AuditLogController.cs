using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AuditLogController : ControllerBase
{
    private readonly IAuditLogService _auditLogService;

    public AuditLogController(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<AuditLogDTO>>>> GetAll()
    {
        var logs = await _auditLogService.GetAll();
        return Ok(new ApiResponse<IEnumerable<AuditLogDTO>> { Success = true, Data = logs, StatusCode = 200 });
    }

    [HttpGet("entity/{entityName}/{entityId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AuditLogDTO>>>> GetByEntity(string entityName, string entityId)
    {
        var logs = await _auditLogService.GetByEntity(entityName, entityId);
        return Ok(new ApiResponse<IEnumerable<AuditLogDTO>> { Success = true, Data = logs, StatusCode = 200 });
    }
}
