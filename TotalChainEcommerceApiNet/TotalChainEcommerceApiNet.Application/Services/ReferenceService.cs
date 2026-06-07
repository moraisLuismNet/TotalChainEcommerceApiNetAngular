using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Application.Interfaces;

namespace TotalChainEcommerceApiNet.Application.Services;

public class ReferenceService : IReferenceService
{
    private readonly IReferenceRepository _repository;
    public List<string> Errors { get; private set; } = new();
    public ReferenceService(IReferenceRepository repository) => _repository = repository;

    public async Task<IEnumerable<ReferenceDTO>> GetAll() =>
        (await _repository.GetAll()).Select(ToDTO);

    public async Task<ReferenceDTO> GetById(string id) =>
        ToDTO((await _repository.GetById(id))!);

    public async Task<ReferenceDTO> GetByIdAsync(string id) =>
        ToDTO((await _repository.GetByIdAsync(id))!);

    public async Task<ReferenceDTO> Add(ReferenceInsertDTO dto)
    {
        Errors.Clear();
        if (!await _repository.SubCategoryExists(dto.SubCategoryId))
        { Errors.Add($"SubCategory with ID {dto.SubCategoryId} does not exist"); return null!; }
        var entity = new Reference
        {
            Id = await _repository.GenerateNextId(), Name = dto.Name, Description = dto.Description,
            SubCategoryId = dto.SubCategoryId, IsActive = true,
        };
        await _repository.Add(entity); await _repository.Save();
        return ToDTO(entity);
    }

    public async Task<ReferenceDTO> Update(string id, ReferenceUpdateDTO dto)
    {
        Errors.Clear();
        var existing = await _repository.GetById(id);
        if (existing == null) { Errors.Add("Reference not found"); return null!; }
        if (!await _repository.SubCategoryExists(dto.SubCategoryId))
        { Errors.Add($"SubCategory with ID {dto.SubCategoryId} does not exist"); return null!; }
        existing.Name = dto.Name; existing.Description = dto.Description;
        existing.SubCategoryId = dto.SubCategoryId; existing.IsActive = dto.IsActive;
        _repository.Update(existing); await _repository.Save();
        return ToDTO(existing);
    }

    public async Task<ReferenceDTO> Delete(string id)
    {
        var entity = await _repository.GetById(id);
        if (entity == null) return null!;
        var dto = ToDTO(entity);
        _repository.Delete(entity); await _repository.Save();
        return dto;
    }

    public async Task<IEnumerable<ReferenceDTO>> GetBySubCategoryId(string id) =>
        (await _repository.GetBySubCategoryId(id)).Select(ToDTO);

    public async Task<IEnumerable<ReferenceDTO>> SearchByName(string text) =>
        (await _repository.SearchByName(text)).Select(ToDTO);

    public async Task<IEnumerable<ReferenceDTO>> GetSortedByName(bool asc) =>
        (await _repository.GetSortedByName(asc)).Select(ToDTO);

    public async Task<bool> ReferenceExists(string id) =>
        await _repository.Exists(id);

    private static ReferenceDTO ToDTO(Reference r)
    {
        if (r == null) return null!;
        return new ReferenceDTO
        {
            Id = r.Id, Name = r.Name, Description = r.Description, SubCategoryId = r.SubCategoryId,
            SubCategoryName = r.SubCategory?.Name, CategoryName = r.SubCategory?.Category?.Name,
            ProductCount = r.Products?.Count ?? 0,
            IsActive = r.IsActive,
        };
    }
}
