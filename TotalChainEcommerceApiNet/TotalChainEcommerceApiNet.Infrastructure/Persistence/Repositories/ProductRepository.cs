using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public ProductRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public async Task<IEnumerable<ProductDTO>> GetAll() =>
        await (from p in _context.Products
               select new ProductDTO
               {
                   Id = p.Id, Code = p.Code, Name = p.Name, Description = p.Description,
                   ImageProduct = p.ImageProduct, ReferenceId = p.ReferenceId,
                    ReferenceName = p.Reference!.Name, SubCategoryName = p.Reference.SubCategory!.Name,
                    CategoryName = p.Reference.SubCategory.Category!.Name, UnitPrice = p.UnitPrice,
                   CostPrice = p.CostPrice, MinStock = p.MinStock, TotalStock = p.Stocks.Sum(s => s.Quantity),
                    IsActive = p.IsActive
               }).AsNoTracking().ToListAsync();

    public async Task<Product?> GetById(string id) =>
        await _context.Products.Include(p => p.Stocks).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Product?> GetByIdAsync(string id) =>
        await _context.Products.Include(p => p.Reference).ThenInclude(r => r.SubCategory).ThenInclude(s => s.Category).Include(p => p.Stocks).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IEnumerable<Product>> GetByReferenceId(string referenceId) =>
        await _context.Products.Where(p => p.ReferenceId == referenceId).Include(p => p.Reference).Include(p => p.Stocks).AsNoTracking().ToListAsync();

    public async Task Add(Product entity) => await _context.Products.AddAsync(entity);
    public void Update(Product entity) => _context.Products.Update(entity);
    public void Delete(Product entity) => _context.Products.Remove(entity);

    public async Task<bool> Exists(string id) =>
        await _context.Products.AnyAsync(p => p.Id == id);

    public async Task<bool> ReferenceExists(string referenceId) =>
        await _context.References.AnyAsync(r => r.Id == referenceId);

    public async Task<IEnumerable<Product>> SearchByName(string text) =>
        await _context.Products.Where(p => p.Name.Contains(text)).AsNoTracking().ToListAsync();

    public async Task<IEnumerable<Product>> SearchByCode(string code) =>
        await _context.Products.Where(p => p.Code.Contains(code)).AsNoTracking().ToListAsync();

    public async Task<IEnumerable<Product>> GetSortedByName(bool ascending)
    {
        var query = _context.Products.AsNoTracking();
        return ascending ? await query.OrderBy(p => p.Name).ToListAsync() : await query.OrderByDescending(p => p.Name).ToListAsync();
    }

    public async Task UpdateAsync(Product entity)
    {
        await _context.SaveChangesAsync();
    }

    public async Task Save() => await _context.SaveChangesAsync();

    public async Task<string> GenerateNextId()
    {
        var ids = await _context.Products.Select(p => p.Id).ToListAsync();
        var maxNum = ids.Where(id => id.StartsWith("prod"))
                        .Select(id => int.TryParse(id[4..], out var n) ? n : 0)
                        .DefaultIfEmpty(0).Max();
        return $"prod{maxNum + 1}";
    }

    public async Task<string> GenerateNextStockId()
    {
        var ids = await _context.Stocks.Select(s => s.Id).ToListAsync();
        var maxNum = ids.Where(id => id.StartsWith("stk"))
                        .Select(id => int.TryParse(id[3..], out var n) ? n : 0)
                        .DefaultIfEmpty(0).Max();
        return $"stk{maxNum + 1}";
    }
}
