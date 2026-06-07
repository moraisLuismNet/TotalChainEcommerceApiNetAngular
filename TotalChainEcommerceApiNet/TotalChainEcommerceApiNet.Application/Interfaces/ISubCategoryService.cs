using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface ISubCategoryService : IService<SubCategoryDTO, SubCategoryInsertDTO, SubCategoryUpdateDTO>
{
    Task<IEnumerable<SubCategoryDTO>> GetByCategoryId(string categoryId);
    Task<IEnumerable<SubCategoryDTO>> SearchByName(string text);
    Task<IEnumerable<SubCategoryDTO>> GetSortedByName(bool ascending);
    Task<SubCategoryDTO> GetByIdAsync(string id);
    Task<bool> SubCategoryExists(string id);
}
