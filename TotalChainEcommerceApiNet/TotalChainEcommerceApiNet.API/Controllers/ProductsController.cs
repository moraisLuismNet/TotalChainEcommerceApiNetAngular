using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductDTO>>>> GetAll()
    {
        var products = await _productService.GetAll();
        return Ok(new ApiResponse<IEnumerable<ProductDTO>> { Success = true, Data = products, StatusCode = 200 });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProductDTO>>> GetById(string id)
    {
        var product = await _productService.GetById(id);
        if (product == null)
            return NotFound(new ApiResponse<ProductDTO> { Success = false, Message = "Product not found", StatusCode = 404 });
        return Ok(new ApiResponse<ProductDTO> { Success = true, Data = product, StatusCode = 200 });
    }

    [HttpGet("by-reference/{referenceId}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductDTO>>>> GetByReferenceId(string referenceId)
    {
        var products = await _productService.GetByReferenceId(referenceId);
        return Ok(new ApiResponse<IEnumerable<ProductDTO>> { Success = true, Data = products, StatusCode = 200 });
    }

    [HttpGet("search/name/{text}")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductDTO>>>> SearchByName(string text)
    {
        var products = await _productService.SearchByName(text);
        return Ok(new ApiResponse<IEnumerable<ProductDTO>> { Success = true, Data = products, StatusCode = 200 });
    }

    [HttpGet("search/code/{code}")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductDTO>>>> SearchByCode(string code)
    {
        var products = await _productService.SearchByCode(code);
        return Ok(new ApiResponse<IEnumerable<ProductDTO>> { Success = true, Data = products, StatusCode = 200 });
    }

    [HttpGet("sorted")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<IEnumerable<ProductDTO>>>> GetSorted([FromQuery] bool ascending = true)
    {
        var products = await _productService.GetSortedByName(ascending);
        return Ok(new ApiResponse<IEnumerable<ProductDTO>> { Success = true, Data = products, StatusCode = 200 });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ProductDTO>>> Create([FromBody] ProductInsertDTO dto)
    {
        var product = await _productService.Add(dto);
        if (product == null && _productService.Errors.Any())
            return BadRequest(new ApiResponse<ProductDTO> { Success = false, Errors = _productService.Errors, StatusCode = 400 });
        return CreatedAtAction(nameof(GetById), new { id = product!.Id }, new ApiResponse<ProductDTO> { Success = true, Data = product, StatusCode = 201 });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ProductDTO>>> Update(string id, [FromBody] ProductUpdateDTO dto)
    {
        var product = await _productService.Update(id, dto);
        if (product == null && _productService.Errors.Any())
            return BadRequest(new ApiResponse<ProductDTO> { Success = false, Errors = _productService.Errors, StatusCode = 400 });
        if (product == null)
            return NotFound(new ApiResponse<ProductDTO> { Success = false, Message = "Product not found", StatusCode = 404 });
        return Ok(new ApiResponse<ProductDTO> { Success = true, Data = product, StatusCode = 200 });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<ProductDTO>>> Delete(string id)
    {
        var product = await _productService.Delete(id);
        if (product == null)
            return NotFound(new ApiResponse<ProductDTO> { Success = false, Message = "Product not found", StatusCode = 404 });
        return Ok(new ApiResponse<ProductDTO> { Success = true, Data = product, StatusCode = 200 });
    }

    [HttpPatch("{id}/stock")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateStock(string id, [FromBody] int amount)
    {
        await _productService.UpdateStock(id, amount);
        var product = await _productService.GetById(id);
        var totalStock = product?.TotalStock ?? 0;
        return Ok(new ApiResponse<object> { Success = true, Message = "Stock updated successfully", Data = new { newStock = totalStock }, StatusCode = 200 });
    }
}
