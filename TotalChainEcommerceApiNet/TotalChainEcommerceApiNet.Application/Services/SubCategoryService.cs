using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Application.Interfaces;

namespace TotalChainEcommerceApiNet.Application.Services;

public class SubCategoryService : ISubCategoryService
{
    private readonly ISubCategoryRepository _repository;

    public List<string> Errors { get; private set; } = new();

    public SubCategoryService(ISubCategoryRepository repository) => _repository = repository;

    public async Task<IEnumerable<SubCategoryDTO>> GetAll() =>
        (await _repository.GetAll()).Select(ToDTO);

    public async Task<SubCategoryDTO> GetById(string id) =>
        ToDTO((await _repository.GetById(id))!);

    public async Task<SubCategoryDTO> GetByIdAsync(string id) =>
        ToDTO((await _repository.GetByIdAsync(id))!);

    public async Task<SubCategoryDTO> Add(SubCategoryInsertDTO dto)
    {
        Errors.Clear();
        if (!await _repository.CategoryExists(dto.CategoryId))
        {
            Errors.Add($"Category with ID {dto.CategoryId} does not exist");
            return null!;
        }
        var entity = new SubCategory
        {
            Id = await _repository.GenerateNextId(), Name = dto.Name, Description = dto.Description,
            CategoryId = dto.CategoryId, IsActive = true,
        };
        await _repository.Add(entity);
        await _repository.Save();
        return ToDTO(entity);
    }

    public async Task<SubCategoryDTO> Update(string id, SubCategoryUpdateDTO dto)
    {
        Errors.Clear();
        var existing = await _repository.GetById(id);
        if (existing == null) { Errors.Add("SubCategory not found"); return null!; }
        if (!await _repository.CategoryExists(dto.CategoryId))
        { Errors.Add($"Category with ID {dto.CategoryId} does not exist"); return null!; }
        existing.Name = dto.Name; existing.Description = dto.Description;
        existing.CategoryId = dto.CategoryId; existing.IsActive = dto.IsActive;
        _repository.Update(existing);
        await _repository.Save();
        return ToDTO(existing);
    }

    public async Task<SubCategoryDTO> Delete(string id)
    {
        var entity = await _repository.GetById(id);
        if (entity == null) return null!;
        var dto = ToDTO(entity);
        _repository.Delete(entity);
        await _repository.Save();
        return dto;
    }

    public async Task<IEnumerable<SubCategoryDTO>> GetByCategoryId(string id) =>
        (await _repository.GetByCategoryId(id)).Select(ToDTO);

    public async Task<IEnumerable<SubCategoryDTO>> SearchByName(string text) =>
        (await _repository.SearchByName(text)).Select(ToDTO);

    public async Task<IEnumerable<SubCategoryDTO>> GetSortedByName(bool asc) =>
        (await _repository.GetSortedByName(asc)).Select(ToDTO);

    public async Task<bool> SubCategoryExists(string id) =>
        await _repository.Exists(id);

    private static SubCategoryDTO ToDTO(SubCategory s)
    {
        if (s == null) return null!;
        return new SubCategoryDTO
        {
            Id = s.Id, Name = s.Name, Description = s.Description, CategoryId = s.CategoryId,
            CategoryName = s.Category?.Name, ReferenceCount = s.References?.Count ?? 0, IsActive = s.IsActive,
        };
    }
}
