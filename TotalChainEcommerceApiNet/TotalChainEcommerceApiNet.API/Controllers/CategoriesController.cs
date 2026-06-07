using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<CategoryDTO>>>> GetAll()
    {
        var categories = await _categoryService.GetAll();
        return Ok(new ApiResponse<IEnumerable<CategoryDTO>> { Success = true, Data = categories, StatusCode = 200 });
    }

    [HttpGet("{id}")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<CategoryDTO>>> GetById(string id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category == null)
            return NotFound(new ApiResponse<CategoryDTO> { Success = false, Message = "Category not found", StatusCode = 404 });
        return Ok(new ApiResponse<CategoryDTO> { Success = true, Data = category, StatusCode = 200 });
    }

    [HttpGet("search/{text}")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CategoryDTO>>>> SearchByName(string text)
    {
        var categories = await _categoryService.SearchByName(text);
        return Ok(new ApiResponse<IEnumerable<CategoryDTO>> { Success = true, Data = categories, StatusCode = 200 });
    }

    [HttpGet("sorted")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CategoryDTO>>>> GetSorted([FromQuery] bool ascending = true)
    {
        var categories = await _categoryService.GetSortedByName(ascending);
        return Ok(new ApiResponse<IEnumerable<CategoryDTO>> { Success = true, Data = categories, StatusCode = 200 });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<CategoryDTO>>> Create([FromBody] CategoryInsertDTO dto)
    {
        var category = await _categoryService.Add(dto);
        if (category == null && _categoryService.Errors.Any())
            return BadRequest(new ApiResponse<CategoryDTO> { Success = false, Errors = _categoryService.Errors, StatusCode = 400 });
        return CreatedAtAction(nameof(GetById), new { id = category!.Id }, new ApiResponse<CategoryDTO> { Success = true, Data = category, StatusCode = 201 });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<CategoryDTO>>> Update(string id, [FromBody] CategoryUpdateDTO dto)
    {
        var category = await _categoryService.Update(id, dto);
        if (category == null && _categoryService.Errors.Any())
            return BadRequest(new ApiResponse<CategoryDTO> { Success = false, Errors = _categoryService.Errors, StatusCode = 400 });
        if (category == null)
            return NotFound(new ApiResponse<CategoryDTO> { Success = false, Message = "Category not found", StatusCode = 404 });
        return Ok(new ApiResponse<CategoryDTO> { Success = true, Data = category, StatusCode = 200 });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<CategoryDTO>>> Delete(string id)
    {
        var category = await _categoryService.Delete(id);
        if (category == null)
            return NotFound(new ApiResponse<CategoryDTO> { Success = false, Message = "Category not found", StatusCode = 404 });
        return Ok(new ApiResponse<CategoryDTO> { Success = true, Data = category, StatusCode = 200 });
    }
}
