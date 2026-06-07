using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<IEnumerable<Order>> GetOrdersByUserEmail(string userEmail);
    Task<Order?> GetOrderWithDetails(int orderId);
    Task<IEnumerable<Order>> GetOrders();
    Task<Order?> GetOrderByCartId(int cartId);
}
