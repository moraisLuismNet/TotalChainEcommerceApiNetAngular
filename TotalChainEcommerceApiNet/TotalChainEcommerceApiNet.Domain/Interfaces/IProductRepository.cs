using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<ProductDTO>> GetAll();
    Task<Product?> GetByIdAsync(string id);
    Task<IEnumerable<Product>> GetByReferenceId(string referenceId);
    Task<IEnumerable<Product>> SearchByName(string text);
    Task<IEnumerable<Product>> SearchByCode(string code);
    Task<IEnumerable<Product>> GetSortedByName(bool ascending);
    Task<bool> Exists(string id);
    Task<bool> ReferenceExists(string referenceId);
    Task UpdateAsync(Product entity);
    Task<string> GenerateNextId();
    Task<string> GenerateNextStockId();
}
