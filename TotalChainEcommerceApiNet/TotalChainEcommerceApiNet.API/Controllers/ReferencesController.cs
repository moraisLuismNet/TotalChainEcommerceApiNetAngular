using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReferencesController : ControllerBase
{
    private readonly IReferenceService _referenceService;

    public ReferencesController(IReferenceService referenceService)
    {
        _referenceService = referenceService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReferenceDTO>>>> GetAll()
    {
        var references = await _referenceService.GetAll();
        return Ok(new ApiResponse<IEnumerable<ReferenceDTO>> { Success = true, Data = references, StatusCode = 200 });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ReferenceDTO>>> GetById(string id)
    {
        var reference = await _referenceService.GetByIdAsync(id);
        if (reference == null)
            return NotFound(new ApiResponse<ReferenceDTO> { Success = false, Message = "Reference not found", StatusCode = 404 });
        return Ok(new ApiResponse<ReferenceDTO> { Success = true, Data = reference, StatusCode = 200 });
    }

    [HttpGet("by-subcategory/{subCategoryId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReferenceDTO>>>> GetBySubCategoryId(string subCategoryId)
    {
        var references = await _referenceService.GetBySubCategoryId(subCategoryId);
        return Ok(new ApiResponse<IEnumerable<ReferenceDTO>> { Success = true, Data = references, StatusCode = 200 });
    }

    [HttpGet("search/{text}")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReferenceDTO>>>> SearchByName(string text)
    {
        var references = await _referenceService.SearchByName(text);
        return Ok(new ApiResponse<IEnumerable<ReferenceDTO>> { Success = true, Data = references, StatusCode = 200 });
    }

    [HttpGet("sorted")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ReferenceDTO>>>> GetSorted([FromQuery] bool ascending = true)
    {
        var references = await _referenceService.GetSortedByName(ascending);
        return Ok(new ApiResponse<IEnumerable<ReferenceDTO>> { Success = true, Data = references, StatusCode = 200 });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ReferenceDTO>>> Create([FromBody] ReferenceInsertDTO dto)
    {
        var reference = await _referenceService.Add(dto);
        if (reference == null && _referenceService.Errors.Any())
            return BadRequest(new ApiResponse<ReferenceDTO> { Success = false, Errors = _referenceService.Errors, StatusCode = 400 });
        return CreatedAtAction(nameof(GetById), new { id = reference!.Id }, new ApiResponse<ReferenceDTO> { Success = true, Data = reference, StatusCode = 201 });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ReferenceDTO>>> Update(string id, [FromBody] ReferenceUpdateDTO dto)
    {
        var reference = await _referenceService.Update(id, dto);
        if (reference == null && _referenceService.Errors.Any())
            return BadRequest(new ApiResponse<ReferenceDTO> { Success = false, Errors = _referenceService.Errors, StatusCode = 400 });
        if (reference == null)
            return NotFound(new ApiResponse<ReferenceDTO> { Success = false, Message = "Reference not found", StatusCode = 404 });
        return Ok(new ApiResponse<ReferenceDTO> { Success = true, Data = reference, StatusCode = 200 });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<ReferenceDTO>>> Delete(string id)
    {
        var reference = await _referenceService.Delete(id);
        if (reference == null)
            return NotFound(new ApiResponse<ReferenceDTO> { Success = false, Message = "Reference not found", StatusCode = 404 });
        return Ok(new ApiResponse<ReferenceDTO> { Success = true, Data = reference, StatusCode = 200 });
    }
}
