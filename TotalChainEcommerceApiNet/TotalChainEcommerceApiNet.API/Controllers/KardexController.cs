using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KardexController : ControllerBase
{
    private readonly IKardexService _kardexService;

    public KardexController(IKardexService kardexService)
    {
        _kardexService = kardexService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<KardexDTO>>>> GetAll()
    {
        var records = await _kardexService.GetAll();
        return Ok(new ApiResponse<IEnumerable<KardexDTO>> { Success = true, Data = records, StatusCode = 200 });
    }

    [HttpGet("{id}")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<KardexDTO>>> GetById(int id)
    {
        var record = await _kardexService.GetById(id);
        if (record == null)
            return NotFound(new ApiResponse<KardexDTO> { Success = false, Message = "Kardex record not found", StatusCode = 404 });
        return Ok(new ApiResponse<KardexDTO> { Success = true, Data = record, StatusCode = 200 });
    }

    [HttpGet("Product/{productId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<KardexDTO>>>> GetByProductId(string productId)
    {
        var records = await _kardexService.GetByProductId(productId);
        return Ok(new ApiResponse<IEnumerable<KardexDTO>> { Success = true, Data = records, StatusCode = 200 });
    }

    [HttpGet("date-range")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<IEnumerable<KardexDTO>>>> GetByDateRange([FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var records = await _kardexService.GetByDateRangeAsync(from, to);
        return Ok(new ApiResponse<IEnumerable<KardexDTO>> { Success = true, Data = records, StatusCode = 200 });
    }

    [HttpPost("entry")]
    public async Task<ActionResult<ApiResponse<KardexDTO>>> RegisterEntry([FromBody] KardexMovementDTO dto)
    {
        try
        {
            var record = await _kardexService.RegisterEntry(dto.ProductId, dto.Quantity);
            return CreatedAtAction(nameof(GetById), new { id = record.Id }, new ApiResponse<KardexDTO> { Success = true, Data = record, StatusCode = 201 });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<KardexDTO> { Success = false, Message = ex.Message, StatusCode = 400 });
        }
    }

    [HttpPost("exit")]
    public async Task<ActionResult<ApiResponse<KardexDTO>>> RegisterExit([FromBody] KardexMovementDTO dto)
    {
        try
        {
            var record = await _kardexService.RegisterExit(dto.ProductId, dto.Quantity);
            return CreatedAtAction(nameof(GetById), new { id = record.Id }, new ApiResponse<KardexDTO> { Success = true, Data = record, StatusCode = 201 });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<KardexDTO> { Success = false, Message = ex.Message, StatusCode = 400 });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiResponse<KardexDTO> { Success = false, Message = ex.Message, StatusCode = 400 });
        }
    }
}
