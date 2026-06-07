using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface ISubCategoryRepository : IRepository<SubCategory>
{
    Task<IEnumerable<SubCategory>> GetAll();
    Task<SubCategory?> GetByIdAsync(string id);
    Task<IEnumerable<SubCategory>> GetByCategoryId(string categoryId);
    Task<IEnumerable<SubCategory>> SearchByName(string text);
    Task<IEnumerable<SubCategory>> GetSortedByName(bool ascending);
    Task<bool> Exists(string id);
    Task<bool> CategoryExists(string categoryId);
    Task<string> GenerateNextId();
}
