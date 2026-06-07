using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<OrderDTO>>>> GetAll()
    {
        var orders = await _orderService.GetAll();
        return Ok(new ApiResponse<IEnumerable<OrderDTO>> { Success = true, Data = orders, StatusCode = 200 });
    }

    [HttpGet("{email}")]
    public async Task<ActionResult<ApiResponse<IEnumerable<OrderDTO>>>> GetByUser(string email)
    {
        var orders = await _orderService.GetOrdersByUser(email);
        return Ok(new ApiResponse<IEnumerable<OrderDTO>> { Success = true, Data = orders, StatusCode = 200 });
    }

    [HttpPost]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<OrderDTO>>> Create([FromBody] OrderCreateDTO dto)
    {
        var email = User.Identity?.Name ?? "system@totalchain.com";
        var order = await _orderService.CreateOrder(email, dto);
        return Created("", new ApiResponse<OrderDTO> { Success = true, Data = order, StatusCode = 201 });
    }

    [HttpPost("from-cart/{email}")]
    public async Task<ActionResult<ApiResponse<OrderDTO>>> CreateFromCart(string email, [FromBody] OrderCreateDTO dto)
    {
        var order = await _orderService.CreateOrder(email, dto);
        return Created("", new ApiResponse<OrderDTO> { Success = true, Data = order, StatusCode = 201 });
    }

    [HttpPost("cancel/{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Cancel(int id)
    {
        var email = User.Identity?.Name ?? "";
        var result = await _orderService.CancelOrder(id, email);
        if (!result)
            return NotFound(new ApiResponse<object> { Success = false, Message = "Order not found or unauthorized", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Order cancelled successfully", StatusCode = 200 });
    }

    [HttpDelete("{id}/{email}")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<ActionResult<ApiResponse<object>>> Cancel(int id, string email)
    {
        var result = await _orderService.CancelOrder(id, email);
        if (!result)
            return NotFound(new ApiResponse<object> { Success = false, Message = "Order not found or unauthorized", StatusCode = 404 });
        return Ok(new ApiResponse<object> { Success = true, Message = "Order cancelled successfully", StatusCode = 200 });
    }
}
