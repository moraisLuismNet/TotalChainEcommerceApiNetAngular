using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface ICategoryService : IService<CategoryDTO, CategoryInsertDTO, CategoryUpdateDTO>
{
    Task<IEnumerable<CategoryDTO>> SearchByName(string text);
    Task<IEnumerable<CategoryDTO>> GetSortedByName(bool ascending);
    Task<CategoryDTO> GetByIdAsync(string id);
    Task<bool> CategoryExists(string id);
}
