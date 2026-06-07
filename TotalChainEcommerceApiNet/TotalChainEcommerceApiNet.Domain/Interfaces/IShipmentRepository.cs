using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Enums;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface IShipmentRepository
{
    Task<Shipment?> GetById(int id);
    Task<Shipment?> GetByOrderId(int orderId);
    Task<Shipment?> GetByTrackingNumber(string trackingNumber);
    Task<IEnumerable<Shipment>> GetByUserEmail(string userEmail);
    Task<IEnumerable<Shipment>> GetAll();
    Task<IEnumerable<Shipment>> GetByStatus(ShipmentStatus status);
    Task Add(Shipment entity);
    void Update(Shipment entity);
    Task Save();
}
