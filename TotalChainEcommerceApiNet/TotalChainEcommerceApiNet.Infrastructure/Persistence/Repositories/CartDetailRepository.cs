using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class CartDetailRepository : ICartDetailRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public CartDetailRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public async Task<CartDetail?> GetById(string id) =>
        await _context.CartDetails.FindAsync(int.Parse(id));

    public async Task Add(CartDetail entity) => await _context.CartDetails.AddAsync(entity);
    public void Update(CartDetail entity) => _context.CartDetails.Update(entity);
    public void Delete(CartDetail entity) => _context.CartDetails.Remove(entity);
    public async Task Save() => await _context.SaveChangesAsync();

    public async Task<IEnumerable<CartDetail>> GetCartDetailsByCartId(int cartId) =>
        await _context.CartDetails.Include(cd => cd.Product).ThenInclude(p => p.Reference).Where(cd => cd.CartId == cartId).ToListAsync();

    public async Task<CartDetail?> GetCartDetailByCartAndProduct(int cartId, string productId) =>
        await _context.CartDetails.Include(cd => cd.Product).FirstOrDefaultAsync(cd => cd.CartId == cartId && cd.ProductId == productId);

    public async Task DeleteCartDetailsByCartId(int cartId)
    {
        var details = await _context.CartDetails.Where(cd => cd.CartId == cartId).ToListAsync();
        _context.CartDetails.RemoveRange(details);
    }
}
