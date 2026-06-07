using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface ICartService
{
    Task<CartDTO?> GetCartByUser(string userEmail);
    Task<CartDTO?> GetCartByEmail(string email);
    Task<bool> GetCartStatus(string email);
    Task<IEnumerable<CartDTO>> GetAll();
    Task<IEnumerable<CartDTO>> GetDisabledCarts();
    Task<CartDTO> DisableCart(string email);
    Task<CartDTO> EnableCart(string email);
    Task<CartDTO> AddItemToCart(string userEmail, CartItemAddDTO cartItemAddDTO);
    Task<CartDTO> UpdateCartItem(string userEmail, CartItemUpdateDTO cartItemUpdateDTO);
    Task<CartDTO> RemoveCartItem(string userEmail, string productId, int amount = 1);
    Task<CartDTO> ClearCart(string userEmail);
    Task<decimal> GetCartTotal(string userEmail);
    Task UpdateTotalPrice(int cartId, decimal amount);
    Task<CartDTO> GetOrCreateCart(string userEmail);
}
