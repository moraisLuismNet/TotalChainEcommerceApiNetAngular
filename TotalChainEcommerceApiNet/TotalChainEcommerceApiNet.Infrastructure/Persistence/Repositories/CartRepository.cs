using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class CartRepository : ICartRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public CartRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public async Task<Cart?> GetById(string id) =>
        await _context.Carts.FindAsync(int.Parse(id));

    public async Task Add(Cart entity) => await _context.Carts.AddAsync(entity);
    public void Update(Cart entity) => _context.Carts.Update(entity);
    public void Delete(Cart entity) => _context.Carts.Remove(entity);
    public async Task Save() => await _context.SaveChangesAsync();

    public async Task<Cart?> GetCartByUserEmail(string userEmail, bool onlyEnabled = true)
    {
        var query = _context.Carts.Include(c => c.CartDetails).ThenInclude(cd => cd.Product).ThenInclude(p => p.Reference).Where(c => c.UserEmail == userEmail);
        if (onlyEnabled) query = query.Where(c => c.Enabled);
        return await query.FirstOrDefaultAsync();
    }

    public async Task<Cart?> GetCartWithDetails(int cartId) =>
        await _context.Carts.Include(c => c.CartDetails).ThenInclude(cd => cd.Product).Include(c => c.User).FirstOrDefaultAsync(c => c.IdCart == cartId);

    public async Task<IEnumerable<Cart>> GetAllCarts() =>
        await _context.Carts.Include(c => c.CartDetails).ThenInclude(cd => cd.Product).ThenInclude(p => p.Reference).AsNoTracking().ToListAsync();

    public async Task<IEnumerable<Cart>> GetDisabledCarts() =>
        await _context.Carts.Include(c => c.CartDetails).ThenInclude(cd => cd.Product).ThenInclude(p => p.Reference).Where(c => !c.Enabled).AsNoTracking().ToListAsync();
}
