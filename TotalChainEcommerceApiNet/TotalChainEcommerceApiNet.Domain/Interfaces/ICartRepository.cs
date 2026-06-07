using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface ICartRepository : IRepository<Cart>
{
    Task<Cart?> GetCartByUserEmail(string userEmail, bool onlyEnabled = true);
    Task<Cart?> GetCartWithDetails(int cartId);
    Task<IEnumerable<Cart>> GetAllCarts();
    Task<IEnumerable<Cart>> GetDisabledCarts();
}
