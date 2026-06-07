using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface IReferenceRepository : IRepository<Reference>
{
    Task<IEnumerable<Reference>> GetAll();
    Task<Reference?> GetByIdAsync(string id);
    Task<IEnumerable<Reference>> GetBySubCategoryId(string subCategoryId);
    Task<IEnumerable<Reference>> SearchByName(string text);
    Task<IEnumerable<Reference>> GetSortedByName(bool ascending);
    Task<bool> Exists(string id);
    Task<bool> SubCategoryExists(string subCategoryId);
    Task<string> GenerateNextId();
}
