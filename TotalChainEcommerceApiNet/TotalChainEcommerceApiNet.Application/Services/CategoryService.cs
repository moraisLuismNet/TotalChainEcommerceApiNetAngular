using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Application.Interfaces;

namespace TotalChainEcommerceApiNet.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public List<string> Errors { get; private set; } = new();

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<CategoryDTO>> GetAll()
    {
        var categories = await _categoryRepository.GetAll();
        return categories.Select(ToDTO);
    }

    public async Task<CategoryDTO> GetById(string id)
    {
        var category = await _categoryRepository.GetById(id);
        return ToDTO(category!);
    }

    public async Task<CategoryDTO> GetByIdAsync(string id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        return ToDTO(category!);
    }

    public async Task<CategoryDTO> Add(CategoryInsertDTO dto)
    {
        Errors.Clear();
        var category = new Category
        {
            Id = await _categoryRepository.GenerateNextId(),
            Name = dto.Name,
            Description = dto.Description,
            IsActive = true,
        };
        await _categoryRepository.Add(category);
        await _categoryRepository.Save();
        return ToDTO(category);
    }

    public async Task<CategoryDTO> Update(string id, CategoryUpdateDTO dto)
    {
        Errors.Clear();
        var existing = await _categoryRepository.GetById(id);
        if (existing == null) return null!;
        existing.Name = dto.Name;
        existing.Description = dto.Description;
        existing.IsActive = dto.IsActive;
        _categoryRepository.Update(existing);
        await _categoryRepository.Save();
        return ToDTO(existing);
    }

    public async Task<CategoryDTO> Delete(string id)
    {
        var category = await _categoryRepository.GetById(id);
        if (category == null) return null!;
        var dto = ToDTO(category);
        _categoryRepository.Delete(category);
        await _categoryRepository.Save();
        return dto;
    }

    public async Task<IEnumerable<CategoryDTO>> SearchByName(string text) =>
        (await _categoryRepository.SearchByName(text)).Select(ToDTO);

    public async Task<IEnumerable<CategoryDTO>> GetSortedByName(bool ascending) =>
        (await _categoryRepository.GetSortedByName(ascending)).Select(ToDTO);

    public async Task<bool> CategoryExists(string id) =>
        await _categoryRepository.Exists(id);

    private static CategoryDTO ToDTO(Category c)
    {
        if (c == null) return null!;
        return new CategoryDTO
        {
            Id = c.Id, Name = c.Name, Description = c.Description, IsActive = c.IsActive,
            SubCategoryCount = c.SubCategories?.Count ?? 0,
        };
    }
}
