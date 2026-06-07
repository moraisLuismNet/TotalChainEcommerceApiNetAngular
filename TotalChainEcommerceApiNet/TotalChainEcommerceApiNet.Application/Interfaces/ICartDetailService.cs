using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface ICartDetailService
{
    Task<IEnumerable<CartDetailDTO>> GetCartDetailsByCartId(int cartId);
    Task<CartDetailDTO?> GetCartDetailByAndProduct(int cartId, string productId);
    Task<CartDetailDTO> AddCartDetail(CartDetail cartDetail);
    Task UpdateCartDetail(CartDetail cartDetail);
    Task RemoveCartDetail(CartDetail cartDetail);
    Task<IEnumerable<CartDetailDTO>> GetAll();
    Task<IEnumerable<CartDetailDTO>> GetCartDetails(string userEmail);
    Task<int> GetCartItemCount(string userEmail);
    Task<CartDetailDTO> AddToCartDetailAndCart(string userEmail, CartItemAddDTO cartItemAddDTO);
    Task<bool> RemoveToCartDetailAndCart(string userEmail, string productId, int amount = 1);
}
