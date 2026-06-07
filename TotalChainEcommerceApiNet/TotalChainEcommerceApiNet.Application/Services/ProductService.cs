using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Application.Interfaces;

namespace TotalChainEcommerceApiNet.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    public List<string> Errors { get; private set; } = new();
    public ProductService(IProductRepository repository) => _repository = repository;

    public async Task<IEnumerable<ProductDTO>> GetAll() =>
        await _repository.GetAll();

    public async Task<ProductDTO> GetById(string id) =>
        ToDTO((await _repository.GetByIdAsync(id))!);

    public async Task<ProductDTO> Add(ProductInsertDTO dto)
    {
        Errors.Clear();
        if (!await _repository.ReferenceExists(dto.ReferenceId))
        { Errors.Add($"Reference with ID {dto.ReferenceId} does not exist"); return null!; }
        var product = new Product
        {
            Id = await _repository.GenerateNextId(), Code = dto.Code, Name = dto.Name,
            Description = dto.Description, ImageProduct = dto.ImageProduct ?? "https://imgur.com/Zemqvh3.png",
            ReferenceId = dto.ReferenceId, UnitPrice = dto.UnitPrice, CostPrice = dto.CostPrice,
            MinStock = dto.MinStock, IsActive = true,
        };
        if (dto.InitialStock > 0)
        {
            product.Stocks.Add(new Stock
            {
                Id = await _repository.GenerateNextStockId(), ProductId = product.Id, Quantity = dto.InitialStock,
                Warehouse = "Main", CreatedBy = "system"
            });
        }
        await _repository.Add(product); await _repository.Save();
        var full = await _repository.GetByIdAsync(product.Id);
        return ToDTO(full!);
    }

    public async Task<ProductDTO> Update(string id, ProductUpdateDTO dto)
    {
        Errors.Clear();
        var existing = await _repository.GetById(id);
        if (existing == null) return null!;
        if (!await _repository.ReferenceExists(dto.ReferenceId))
        { Errors.Add($"Reference with ID {dto.ReferenceId} does not exist"); return null!; }
        existing.Code = dto.Code; existing.Name = dto.Name; existing.Description = dto.Description;
        existing.ImageProduct = dto.ImageProduct; existing.ReferenceId = dto.ReferenceId;
        existing.UnitPrice = dto.UnitPrice; existing.CostPrice = dto.CostPrice;
        existing.MinStock = dto.MinStock; existing.IsActive = dto.IsActive;
        if (existing.Stocks != null && existing.Stocks.Any())
        {
            var stock = existing.Stocks.First();
            stock.Quantity = dto.Stock;
            stock.UpdatedAt = DateTime.UtcNow;
        }
        else if (dto.Stock > 0)
        {
            existing.Stocks.Add(new Stock
            {
                Id = await _repository.GenerateNextStockId(), ProductId = existing.Id, Quantity = dto.Stock,
                Warehouse = "Main", CreatedBy = "system"
            });
        }
        await _repository.UpdateAsync(existing);
        var full = await _repository.GetByIdAsync(existing.Id);
        return ToDTO(full!);
    }

    public async Task<ProductDTO> Delete(string id)
    {
        var product = await _repository.GetById(id);
        if (product == null) return null!;
        var dto = ToDTO(product);
        _repository.Delete(product); await _repository.Save();
        return dto;
    }

    public async Task<IEnumerable<ProductDTO>> GetByReferenceId(string id) =>
        (await _repository.GetByReferenceId(id)).Select(ToDTO);

    public async Task<IEnumerable<ProductDTO>> SearchByName(string text)
    {
        var products = await _repository.SearchByName(text);
        var result = new List<ProductDTO>();
        foreach (var p in products)
        {
            var full = await _repository.GetByIdAsync(p.Id);
            result.Add(ToDTO(full!));
        }
        return result;
    }

    public async Task<IEnumerable<ProductDTO>> SearchByCode(string code)
    {
        var products = await _repository.SearchByCode(code);
        var result = new List<ProductDTO>();
        foreach (var p in products)
        {
            var full = await _repository.GetByIdAsync(p.Id);
            result.Add(ToDTO(full!));
        }
        return result;
    }

    public async Task<IEnumerable<ProductDTO>> GetSortedByName(bool asc)
    {
        var products = await _repository.GetSortedByName(asc);
        var result = new List<ProductDTO>();
        foreach (var p in products)
        {
            var full = await _repository.GetByIdAsync(p.Id);
            result.Add(ToDTO(full!));
        }
        return result;
    }

    public async Task UpdateStock(string id, int amount)
    {
        var product = await _repository.GetById(id);
        if (product == null) throw new ArgumentException($"Product with ID {id} not found");
        var totalStock = product.Stocks?.Sum(s => s.Quantity) ?? 0;
        if (amount < 0 && Math.Abs(amount) > totalStock)
            throw new InvalidOperationException("Cannot decrease more than available stock");
        if (product.Stocks != null && product.Stocks.Any())
        {
            var stock = product.Stocks.First();
            stock.Quantity += amount;
            stock.UpdatedAt = DateTime.UtcNow;
        }
        await _repository.UpdateAsync(product);
    }

    public async Task<Product> GetEntityById(string id) =>
        (await _repository.GetByIdAsync(id))!;

    public async Task UpdateEntity(Product product) =>
        await _repository.UpdateAsync(product);

    private static ProductDTO ToDTO(Product p)
    {
        if (p == null) return null!;
        return new ProductDTO
        {
            Id = p.Id, Code = p.Code, Name = p.Name, Description = p.Description,
            ImageProduct = p.ImageProduct, ReferenceId = p.ReferenceId,
            ReferenceName = p.Reference?.Name, SubCategoryName = p.Reference?.SubCategory?.Name,
            CategoryName = p.Reference?.SubCategory?.Category?.Name, UnitPrice = p.UnitPrice,
            CostPrice = p.CostPrice, MinStock = p.MinStock,
            TotalStock = p.Stocks?.Sum(s => s.Quantity) ?? 0, IsActive = p.IsActive,
        };
    }
}
