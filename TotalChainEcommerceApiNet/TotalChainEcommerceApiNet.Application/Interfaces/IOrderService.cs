using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<OrderDTO>> GetOrdersByUser(string userEmail);
    Task<IEnumerable<OrderDTO>> GetAll();
    Task<OrderDTO> GetById(int orderId);
    Task<OrderDTO> CreateOrder(string userEmail, OrderCreateDTO orderCreateDTO);
    Task CompleteOrderPayment(int orderId);
    Task<bool> CancelOrder(int orderId, string userEmail);
}
