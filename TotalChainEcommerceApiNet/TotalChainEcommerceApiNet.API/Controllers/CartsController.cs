using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartsController : ControllerBase
{
    private readonly ICartService _cartService;
    private readonly ICartDetailService _cartDetailService;

    public CartsController(ICartService cartService, ICartDetailService cartDetailService)
    {
        _cartService = cartService;
        _cartDetailService = cartDetailService;
    }

    [HttpGet("{email}")]
    public async Task<ActionResult<ApiResponse<CartDTO>>> GetCartByUser(string email)
    {
        var cart = await _cartService.GetCartByUser(email);
        if (cart == null)
            return NotFound(new ApiResponse<CartDTO> { Success = false, Message = "Cart not found", StatusCode = 404 });
        return Ok(new ApiResponse<CartDTO> { Success = true, Data = cart, StatusCode = 200 });
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<CartDTO>>>> GetAll()
    {
        var carts = await _cartService.GetAll();
        return Ok(new ApiResponse<IEnumerable<CartDTO>> { Success = true, Data = carts, StatusCode = 200 });
    }

    [HttpGet("disabled")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<IEnumerable<CartDTO>>>> GetDisabledCarts()
    {
        var carts = await _cartService.GetDisabledCarts();
        return Ok(new ApiResponse<IEnumerable<CartDTO>> { Success = true, Data = carts, StatusCode = 200 });
    }

    [HttpPost("{email}/items")]
    public async Task<ActionResult<ApiResponse<CartDTO>>> AddItem(string email, [FromBody] CartItemAddDTO dto)
    {
        var cart = await _cartService.AddItemToCart(email, dto);
        return Ok(new ApiResponse<CartDTO> { Success = true, Data = cart, StatusCode = 200 });
    }

    [HttpPut("{email}/items")]
    public async Task<ActionResult<ApiResponse<CartDTO>>> UpdateItem(string email, [FromBody] CartItemUpdateDTO dto)
    {
        var cart = await _cartService.UpdateCartItem(email, dto);
        return Ok(new ApiResponse<CartDTO> { Success = true, Data = cart, StatusCode = 200 });
    }

    [HttpDelete("{email}/items/{productId}")]
    public async Task<ActionResult<ApiResponse<CartDTO>>> RemoveItem(string email, string productId, [FromQuery] int amount = 1)
    {
        var cart = await _cartService.RemoveCartItem(email, productId, amount);
        return Ok(new ApiResponse<CartDTO> { Success = true, Data = cart, StatusCode = 200 });
    }

    [HttpDelete("{email}/clear")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<CartDTO>>> ClearCart(string email)
    {
        var cart = await _cartService.ClearCart(email);
        return Ok(new ApiResponse<CartDTO> { Success = true, Data = cart, StatusCode = 200 });
    }

    [HttpPatch("{email}/disable")]
    public async Task<ActionResult<ApiResponse<CartDTO>>> DisableCart(string email)
    {
        var cart = await _cartService.DisableCart(email);
        return Ok(new ApiResponse<CartDTO> { Success = true, Data = cart, StatusCode = 200 });
    }

    [HttpPatch("{email}/enable")]
    public async Task<ActionResult<ApiResponse<CartDTO>>> EnableCart(string email)
    {
        var cart = await _cartService.EnableCart(email);
        return Ok(new ApiResponse<CartDTO> { Success = true, Data = cart, StatusCode = 200 });
    }

    [HttpGet("{email}/total")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<decimal>>> GetTotal(string email)
    {
        var total = await _cartService.GetCartTotal(email);
        return Ok(new ApiResponse<decimal> { Success = true, Data = total, StatusCode = 200 });
    }

    [HttpGet("{email}/status")]
    public async Task<ActionResult<ApiResponse<bool>>> GetStatus(string email)
    {
        var status = await _cartService.GetCartStatus(email);
        return Ok(new ApiResponse<bool> { Success = true, Data = status, StatusCode = 200 });
    }

    [HttpGet("{email}/details")]
    public async Task<ActionResult<ApiResponse<IEnumerable<CartDetailDTO>>>> GetCartDetails(string email)
    {
        var details = await _cartDetailService.GetCartDetails(email);
        return Ok(new ApiResponse<IEnumerable<CartDetailDTO>> { Success = true, Data = details, StatusCode = 200 });
    }

    [HttpGet("{email}/count")]
    public async Task<ActionResult<ApiResponse<int>>> GetItemCount(string email)
    {
        var count = await _cartDetailService.GetCartItemCount(email);
        return Ok(new ApiResponse<int> { Success = true, Data = count, StatusCode = 200 });
    }
}
