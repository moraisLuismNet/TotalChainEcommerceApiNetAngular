using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IShipmentService
{
    Task<ShipmentDTO> CreateShipment(int orderId, string userEmail, string destinationAddress);
    Task<ShipmentDTO?> GetByOrderId(int orderId);
    Task<ShipmentDTO?> GetByTrackingNumber(string trackingNumber);
    Task<IEnumerable<ShipmentDTO>> GetByUserEmail(string userEmail);
    Task<IEnumerable<ShipmentDTO>> GetAll();
}
