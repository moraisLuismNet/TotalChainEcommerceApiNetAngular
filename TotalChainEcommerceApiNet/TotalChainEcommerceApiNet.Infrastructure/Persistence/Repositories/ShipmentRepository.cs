using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Enums;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class ShipmentRepository : IShipmentRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public ShipmentRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public async Task<Shipment?> GetById(int id) =>
        await _context.Set<Shipment>().FirstOrDefaultAsync(s => s.Id == id);

    public async Task<Shipment?> GetByOrderId(int orderId) =>
        await _context.Set<Shipment>().FirstOrDefaultAsync(s => s.OrderId == orderId);

    public async Task<Shipment?> GetByTrackingNumber(string trackingNumber) =>
        await _context.Set<Shipment>().FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber);

    public async Task<IEnumerable<Shipment>> GetByUserEmail(string userEmail) =>
        await _context.Set<Shipment>().Where(s => s.UserEmail == userEmail).OrderByDescending(s => s.CreatedAt).ToListAsync();

    public async Task<IEnumerable<Shipment>> GetAll() =>
        await _context.Set<Shipment>().OrderByDescending(s => s.CreatedAt).ToListAsync();

    public async Task<IEnumerable<Shipment>> GetByStatus(ShipmentStatus status) =>
        await _context.Set<Shipment>().Where(s => s.Status == status).ToListAsync();

    public async Task Add(Shipment entity) => await _context.Set<Shipment>().AddAsync(entity);
    public void Update(Shipment entity) => _context.Set<Shipment>().Update(entity);
    public async Task Save() => await _context.SaveChangesAsync();
}
