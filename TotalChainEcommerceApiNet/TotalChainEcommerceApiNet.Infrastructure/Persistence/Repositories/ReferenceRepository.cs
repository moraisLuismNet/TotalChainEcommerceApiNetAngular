using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class ReferenceRepository : IReferenceRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public ReferenceRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public async Task<IEnumerable<Reference>> GetAll() =>
        await _context.References.Include(r => r.SubCategory).ThenInclude(s => s.Category).Include(r => r.Products).AsNoTracking().ToListAsync();

    public async Task<Reference?> GetById(string id) =>
        await _context.References.FindAsync(id);

    public async Task<Reference?> GetByIdAsync(string id) =>
        await _context.References.Include(r => r.SubCategory).ThenInclude(s => s.Category).Include(r => r.Products).FirstOrDefaultAsync(r => r.Id == id);

    public async Task<IEnumerable<Reference>> GetBySubCategoryId(string subCategoryId) =>
        await _context.References.Where(r => r.SubCategoryId == subCategoryId).Include(r => r.SubCategory).ThenInclude(s => s.Category).Include(r => r.Products).AsNoTracking().ToListAsync();

    public async Task Add(Reference entity) => await _context.References.AddAsync(entity);
    public void Update(Reference entity) => _context.References.Update(entity);
    public void Delete(Reference entity) => _context.References.Remove(entity);

    public async Task<bool> Exists(string id) =>
        await _context.References.AnyAsync(r => r.Id == id);

    public async Task<bool> SubCategoryExists(string subCategoryId) =>
        await _context.SubCategories.AnyAsync(s => s.Id == subCategoryId);

    public async Task Save() => await _context.SaveChangesAsync();

    public async Task<string> GenerateNextId()
    {
        var ids = await _context.References.Select(r => r.Id).ToListAsync();
        var maxNum = ids.Where(id => id.StartsWith("ref"))
                        .Select(id => int.TryParse(id[3..], out var n) ? n : 0)
                        .DefaultIfEmpty(0).Max();
        return $"ref{maxNum + 1}";
    }

    public async Task<IEnumerable<Reference>> SearchByName(string text) =>
        await _context.References.Where(r => r.Name.Contains(text)).Include(r => r.SubCategory).ThenInclude(s => s.Category).Include(r => r.Products).AsNoTracking().ToListAsync();

    public async Task<IEnumerable<Reference>> GetSortedByName(bool ascending)
    {
        var query = _context.References.Include(r => r.SubCategory).ThenInclude(s => s.Category).Include(r => r.Products).AsNoTracking();
        return ascending ? await query.OrderBy(r => r.Name).ToListAsync() : await query.OrderByDescending(r => r.Name).ToListAsync();
    }
}
