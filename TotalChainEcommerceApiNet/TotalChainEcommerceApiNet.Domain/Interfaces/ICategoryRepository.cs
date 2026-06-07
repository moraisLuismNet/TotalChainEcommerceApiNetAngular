using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<IEnumerable<Category>> GetAll();
    Task<Category?> GetByIdAsync(string id);
    Task<IEnumerable<Category>> SearchByName(string text);
    Task<IEnumerable<Category>> GetSortedByName(bool ascending);
    Task<bool> Exists(string id);
    Task<string> GenerateNextId();
}
