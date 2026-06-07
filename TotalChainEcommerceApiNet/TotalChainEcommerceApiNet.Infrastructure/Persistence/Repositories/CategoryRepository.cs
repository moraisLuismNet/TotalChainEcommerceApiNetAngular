using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public CategoryRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public async Task<IEnumerable<Category>> GetAll() =>
        await _context.Categories.Include(c => c.SubCategories).AsNoTracking().ToListAsync();

    public async Task<Category?> GetById(string id) =>
        await _context.Categories.FindAsync(id);

    public async Task<Category?> GetByIdAsync(string id) =>
        await _context.Categories.Include(c => c.SubCategories).FirstOrDefaultAsync(c => c.Id == id);

    public async Task Add(Category entity) =>
        await _context.Categories.AddAsync(entity);

    public void Update(Category entity) => _context.Categories.Update(entity);
    public void Delete(Category entity) => _context.Categories.Remove(entity);

    public async Task<bool> Exists(string id) =>
        await _context.Categories.AnyAsync(c => c.Id == id);

    public async Task Save() =>
        await _context.SaveChangesAsync();

    public async Task<string> GenerateNextId()
    {
        var ids = await _context.Categories.Select(c => c.Id).ToListAsync();
        var maxNum = ids.Where(id => id.StartsWith("cat"))
                        .Select(id => int.TryParse(id[3..], out var n) ? n : 0)
                        .DefaultIfEmpty(0).Max();
        return $"cat{maxNum + 1}";
    }

    public async Task<IEnumerable<Category>> SearchByName(string text) =>
        await _context.Categories.Include(c => c.SubCategories).Where(c => c.Name.Contains(text)).AsNoTracking().ToListAsync();

    public async Task<IEnumerable<Category>> GetSortedByName(bool ascending)
    {
        var query = _context.Categories.Include(c => c.SubCategories).AsNoTracking();
        return ascending ? await query.OrderBy(c => c.Name).ToListAsync() : await query.OrderByDescending(c => c.Name).ToListAsync();
    }
}
