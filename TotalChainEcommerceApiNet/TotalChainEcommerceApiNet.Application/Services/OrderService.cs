using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Application.Interfaces;

namespace TotalChainEcommerceApiNet.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;
    private readonly ICartDetailRepository _cartDetailRepository;

    public OrderService(IOrderRepository orderRepository, ICartRepository cartRepository, ICartDetailRepository cartDetailRepository)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _cartDetailRepository = cartDetailRepository;
    }

    public async Task<IEnumerable<OrderDTO>> GetOrdersByUser(string userEmail) =>
        (await _orderRepository.GetOrdersByUserEmail(userEmail)).Select(ToDTO);

    public async Task<IEnumerable<OrderDTO>> GetAll() =>
        (await _orderRepository.GetOrders()).Select(ToDTO);

    public async Task<OrderDTO> GetById(int orderId) =>
        ToDTO((await _orderRepository.GetOrderWithDetails(orderId))!);

    public async Task<OrderDTO> CreateOrder(string userEmail, OrderCreateDTO dto)
    {
        var cart = await _cartRepository.GetCartByUserEmail(userEmail);
        if (cart == null) throw new ArgumentException("Active cart not found");
        var existingOrder = await _orderRepository.GetOrderByCartId(cart.IdCart);
        if (existingOrder != null && existingOrder.PaidAt == null)
            return ToDTO(existingOrder);
        var cartDetails = await _cartDetailRepository.GetCartDetailsByCartId(cart.IdCart);
        if (!cartDetails.Any()) throw new InvalidOperationException("Cannot create order with empty cart");
        var order = new Order
        {
            UserEmail = userEmail, CartId = cart.IdCart, OrderDate = DateTime.UtcNow,
            Total = cart.TotalPrice, PaymentMethod = dto.PaymentMethod
        };
        await _orderRepository.Add(order);
        await _orderRepository.Save();
        foreach (var detail in cartDetails)
            order.OrderDetails.Add(new OrderDetail { OrderId = order.IdOrder, ProductId = detail.ProductId, Amount = detail.Amount, Price = detail.Price });
        _orderRepository.Update(order);
        await _orderRepository.Save();
        return ToDTO(order);
    }

    public async Task CompleteOrderPayment(int orderId)
    {
        var order = await _orderRepository.GetOrderWithDetails(orderId);
        if (order == null) throw new ArgumentException("Order not found");
        order.PaidAt = DateTime.UtcNow;
        _orderRepository.Update(order);
        var cart = await _cartRepository.GetCartByUserEmail(order.UserEmail);
        if (cart != null)
        {
            cart.Enabled = false;
            cart.TotalPrice = 0;
            _cartRepository.Update(cart);
            await _cartDetailRepository.DeleteCartDetailsByCartId(cart.IdCart);
        }
        await _orderRepository.Save();
    }

    public async Task<bool> CancelOrder(int orderId, string userEmail)
    {
        var order = await _orderRepository.GetOrderWithDetails(orderId);
        if (order == null || order.UserEmail != userEmail || order.PaidAt != null) return false;
        _orderRepository.Delete(order);
        await _orderRepository.Save();
        return true;
    }

    private static OrderDTO ToDTO(Order o)
    {
        if (o == null) return null!;
        return new OrderDTO
        {
            IdOrder = o.IdOrder, UserEmail = o.UserEmail, OrderDate = o.OrderDate,
            PaymentMethod = o.PaymentMethod, Total = o.Total, CartId = o.CartId,
            OrderDetails = o.OrderDetails?.Select(ToDetailDTO).ToList() ?? new()
        };
    }

    private static OrderDetailDTO ToDetailDTO(OrderDetail d)
    {
        if (d == null) return null!;
        return new OrderDetailDTO
        {
            IdOrderDetail = d.IdOrderDetail, OrderId = d.OrderId, ProductId = d.ProductId,
            Amount = d.Amount, Price = d.Price, Total = d.Total,
            ProductName = d.Product?.Name ?? string.Empty, ProductCode = d.Product?.Code ?? string.Empty
        };
    }
}
