using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class KardexRepository : IKardexRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public KardexRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public async Task<Kardex?> GetById(string id) =>
        await _context.Kardexes.Include(k => k.Product).FirstOrDefaultAsync(k => k.Id == int.Parse(id));

    public async Task<IEnumerable<Kardex>> GetAll() =>
        await _context.Kardexes.Include(k => k.Product).OrderByDescending(k => k.Id).AsNoTracking().ToListAsync();

    public async Task<IEnumerable<Kardex>> GetByProductId(string productId) =>
        await _context.Kardexes.Include(k => k.Product).Where(k => k.ProductId == productId).OrderByDescending(k => k.Id).AsNoTracking().ToListAsync();

    public async Task<IEnumerable<Kardex>> GetByDateRangeAsync(DateTime from, DateTime to) =>
        await _context.Kardexes.Include(k => k.Product).Where(k => k.Date >= from && k.Date <= to).OrderByDescending(k => k.Date).AsNoTracking().ToListAsync();

    public async Task Add(Kardex entity) => await _context.Kardexes.AddAsync(entity);
    public void Update(Kardex entity) => _context.Kardexes.Update(entity);
    public void Delete(Kardex entity) => _context.Kardexes.Remove(entity);
    public async Task Save() => await _context.SaveChangesAsync();
}
