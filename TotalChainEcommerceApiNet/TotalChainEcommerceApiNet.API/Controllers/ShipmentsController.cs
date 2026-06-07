using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ShipmentsController : ControllerBase
{
    private readonly IShipmentService _shipmentService;

    public ShipmentsController(IShipmentService shipmentService)
    {
        _shipmentService = shipmentService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<ShipmentDTO>>>> GetAll()
    {
        var shipments = await _shipmentService.GetAll();
        return Ok(new ApiResponse<IEnumerable<ShipmentDTO>> { Success = true, Data = shipments, StatusCode = 200 });
    }

    [HttpGet("order/{orderId}")]
    public async Task<ActionResult<ApiResponse<ShipmentDTO>>> GetByOrderId(int orderId)
    {
        var shipment = await _shipmentService.GetByOrderId(orderId);
        if (shipment == null)
            return NotFound(new ApiResponse<ShipmentDTO> { Success = false, Message = "Shipment not found", StatusCode = 404 });
        return Ok(new ApiResponse<ShipmentDTO> { Success = true, Data = shipment, StatusCode = 200 });
    }

    [HttpGet("tracking/{trackingNumber}")]
    public async Task<ActionResult<ApiResponse<ShipmentDTO>>> GetByTrackingNumber(string trackingNumber)
    {
        var shipment = await _shipmentService.GetByTrackingNumber(trackingNumber);
        if (shipment == null)
            return NotFound(new ApiResponse<ShipmentDTO> { Success = false, Message = "Shipment not found", StatusCode = 404 });
        return Ok(new ApiResponse<ShipmentDTO> { Success = true, Data = shipment, StatusCode = 200 });
    }

    [HttpGet("my")]
    public async Task<ActionResult<ApiResponse<IEnumerable<ShipmentDTO>>>> GetMyShipments()
    {
        var userEmail = User.Identity?.Name ?? string.Empty;
        var shipments = await _shipmentService.GetByUserEmail(userEmail);
        return Ok(new ApiResponse<IEnumerable<ShipmentDTO>> { Success = true, Data = shipments, StatusCode = 200 });
    }
}
