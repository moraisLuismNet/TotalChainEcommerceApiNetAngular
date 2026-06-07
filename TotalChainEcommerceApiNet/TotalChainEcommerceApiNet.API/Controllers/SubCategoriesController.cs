using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubCategoriesController : ControllerBase
{
    private readonly ISubCategoryService _subCategoryService;

    public SubCategoriesController(ISubCategoryService subCategoryService)
    {
        _subCategoryService = subCategoryService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubCategoryDTO>>>> GetAll()
    {
        var subCategories = await _subCategoryService.GetAll();
        return Ok(new ApiResponse<IEnumerable<SubCategoryDTO>> { Success = true, Data = subCategories, StatusCode = 200 });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<SubCategoryDTO>>> GetById(string id)
    {
        var subCategory = await _subCategoryService.GetByIdAsync(id);
        if (subCategory == null)
            return NotFound(new ApiResponse<SubCategoryDTO> { Success = false, Message = "SubCategory not found", StatusCode = 404 });
        return Ok(new ApiResponse<SubCategoryDTO> { Success = true, Data = subCategory, StatusCode = 200 });
    }

    [HttpGet("by-category/{categoryId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubCategoryDTO>>>> GetByCategoryId(string categoryId)
    {
        var subCategories = await _subCategoryService.GetByCategoryId(categoryId);
        return Ok(new ApiResponse<IEnumerable<SubCategoryDTO>> { Success = true, Data = subCategories, StatusCode = 200 });
    }

    [HttpGet("search/{text}")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubCategoryDTO>>>> SearchByName(string text)
    {
        var subCategories = await _subCategoryService.SearchByName(text);
        return Ok(new ApiResponse<IEnumerable<SubCategoryDTO>> { Success = true, Data = subCategories, StatusCode = 200 });
    }

    [HttpGet("sorted")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<IEnumerable<SubCategoryDTO>>>> GetSorted([FromQuery] bool ascending = true)
    {
        var subCategories = await _subCategoryService.GetSortedByName(ascending);
        return Ok(new ApiResponse<IEnumerable<SubCategoryDTO>> { Success = true, Data = subCategories, StatusCode = 200 });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<SubCategoryDTO>>> Create([FromBody] SubCategoryInsertDTO dto)
    {
        var subCategory = await _subCategoryService.Add(dto);
        if (subCategory == null && _subCategoryService.Errors.Any())
            return BadRequest(new ApiResponse<SubCategoryDTO> { Success = false, Errors = _subCategoryService.Errors, StatusCode = 400 });
        return CreatedAtAction(nameof(GetById), new { id = subCategory!.Id }, new ApiResponse<SubCategoryDTO> { Success = true, Data = subCategory, StatusCode = 201 });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<SubCategoryDTO>>> Update(string id, [FromBody] SubCategoryUpdateDTO dto)
    {
        var subCategory = await _subCategoryService.Update(id, dto);
        if (subCategory == null && _subCategoryService.Errors.Any())
            return BadRequest(new ApiResponse<SubCategoryDTO> { Success = false, Errors = _subCategoryService.Errors, StatusCode = 400 });
        if (subCategory == null)
            return NotFound(new ApiResponse<SubCategoryDTO> { Success = false, Message = "SubCategory not found", StatusCode = 404 });
        return Ok(new ApiResponse<SubCategoryDTO> { Success = true, Data = subCategory, StatusCode = 200 });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<SubCategoryDTO>>> Delete(string id)
    {
        var subCategory = await _subCategoryService.Delete(id);
        if (subCategory == null)
            return NotFound(new ApiResponse<SubCategoryDTO> { Success = false, Message = "SubCategory not found", StatusCode = 404 });
        return Ok(new ApiResponse<SubCategoryDTO> { Success = true, Data = subCategory, StatusCode = 200 });
    }
}
