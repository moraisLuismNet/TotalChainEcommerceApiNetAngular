using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public OrderRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public async Task<Order?> GetById(string id) =>
        await _context.Orders.FindAsync(int.Parse(id));

    public async Task Add(Order entity) => await _context.Orders.AddAsync(entity);
    public void Update(Order entity) => _context.Orders.Update(entity);
    public void Delete(Order entity) => _context.Orders.Remove(entity);
    public async Task Save() => await _context.SaveChangesAsync();

    public async Task<IEnumerable<Order>> GetOrders() =>
        await _context.Orders.Include(o => o.OrderDetails).AsNoTracking().ToListAsync();

    public async Task<IEnumerable<Order>> GetOrdersByUserEmail(string userEmail) =>
        await _context.Orders.Include(o => o.OrderDetails).ThenInclude(od => od.Product).ThenInclude(p => p.Reference).Where(o => o.UserEmail == userEmail).OrderByDescending(o => o.OrderDate).AsNoTracking().ToListAsync();

    public async Task<Order?> GetOrderWithDetails(int orderId) =>
        await _context.Orders.Include(o => o.OrderDetails).ThenInclude(od => od.Product).ThenInclude(p => p.Reference).Include(o => o.User).Include(o => o.Cart).FirstOrDefaultAsync(o => o.IdOrder == orderId);

    public async Task<Order?> GetOrderByCartId(int cartId) =>
        await _context.Orders.Include(o => o.OrderDetails).ThenInclude(od => od.Product).ThenInclude(p => p.Reference).FirstOrDefaultAsync(o => o.CartId == cartId);
}
