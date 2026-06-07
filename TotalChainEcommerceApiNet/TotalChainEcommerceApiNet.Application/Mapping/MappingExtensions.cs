using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Application.Mapping;

public static class MappingExtensions
{
    public static CartDTO ToDTO(this Cart cart)
    {
        if (cart == null) return null!;
        return new CartDTO
        {
            IdCart = cart.IdCart, UserEmail = cart.UserEmail, TotalPrice = cart.TotalPrice,
            Enabled = cart.Enabled, CartDetails = cart.CartDetails?.Select(ToDetailDTO).ToList() ?? new()
        };
    }

    private static CartDetailDTO ToDetailDTO(CartDetail d)
    {
        if (d == null) return null!;
        return new CartDetailDTO
        {
            IdCartDetail = d.IdCartDetail, CartId = d.CartId, ProductId = d.ProductId,
            Amount = d.Amount, Price = d.Price, Total = d.Total,
            ProductName = d.Product?.Name ?? string.Empty, ProductCode = d.Product?.Code ?? string.Empty,
            Stock = d.Product?.Stocks?.Sum(s => s.Quantity) ?? 0
        };
    }
}
