using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface ICartDetailRepository : IRepository<CartDetail>
{
    Task<IEnumerable<CartDetail>> GetCartDetailsByCartId(int cartId);
    Task<CartDetail?> GetCartDetailByCartAndProduct(int cartId, string productId);
    Task DeleteCartDetailsByCartId(int cartId);
}
