using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class SubCategoryRepository : ISubCategoryRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public SubCategoryRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public async Task<IEnumerable<SubCategory>> GetAll() =>
        await _context.SubCategories.Include(s => s.Category).Include(s => s.References).AsNoTracking().ToListAsync();

    public async Task<SubCategory?> GetById(string id) =>
        await _context.SubCategories.FindAsync(id);

    public async Task<SubCategory?> GetByIdAsync(string id) =>
        await _context.SubCategories.Include(s => s.Category).Include(s => s.References).FirstOrDefaultAsync(s => s.Id == id);

    public async Task<IEnumerable<SubCategory>> GetByCategoryId(string categoryId) =>
        await _context.SubCategories.Where(s => s.CategoryId == categoryId).Include(s => s.Category).Include(s => s.References).AsNoTracking().ToListAsync();

    public async Task Add(SubCategory entity) => await _context.SubCategories.AddAsync(entity);
    public void Update(SubCategory entity) => _context.SubCategories.Update(entity);
    public void Delete(SubCategory entity) => _context.SubCategories.Remove(entity);

    public async Task<bool> Exists(string id) =>
        await _context.SubCategories.AnyAsync(s => s.Id == id);

    public async Task<bool> CategoryExists(string categoryId) =>
        await _context.Categories.AnyAsync(c => c.Id == categoryId);

    public async Task Save() => await _context.SaveChangesAsync();

    public async Task<string> GenerateNextId()
    {
        var ids = await _context.SubCategories.Select(s => s.Id).ToListAsync();
        var maxNum = ids.Where(id => id.StartsWith("sub"))
                        .Select(id => int.TryParse(id[3..], out var n) ? n : 0)
                        .DefaultIfEmpty(0).Max();
        return $"sub{maxNum + 1}";
    }

    public async Task<IEnumerable<SubCategory>> SearchByName(string text) =>
        await _context.SubCategories.Where(s => s.Name.Contains(text)).Include(s => s.Category).AsNoTracking().ToListAsync();

    public async Task<IEnumerable<SubCategory>> GetSortedByName(bool ascending)
    {
        var query = _context.SubCategories.Include(s => s.Category).AsNoTracking();
        return ascending ? await query.OrderBy(s => s.Name).ToListAsync() : await query.OrderByDescending(s => s.Name).ToListAsync();
    }
}
