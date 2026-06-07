using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IReferenceService : IService<ReferenceDTO, ReferenceInsertDTO, ReferenceUpdateDTO>
{
    Task<IEnumerable<ReferenceDTO>> GetBySubCategoryId(string subCategoryId);
    Task<IEnumerable<ReferenceDTO>> SearchByName(string text);
    Task<IEnumerable<ReferenceDTO>> GetSortedByName(bool ascending);
    Task<ReferenceDTO> GetByIdAsync(string id);
    Task<bool> ReferenceExists(string id);
}
