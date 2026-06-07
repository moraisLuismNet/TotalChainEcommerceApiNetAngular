using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IProductService : IService<ProductDTO, ProductInsertDTO, ProductUpdateDTO>
{
    Task<IEnumerable<ProductDTO>> GetByReferenceId(string referenceId);
    Task<IEnumerable<ProductDTO>> SearchByName(string text);
    Task<IEnumerable<ProductDTO>> SearchByCode(string code);
    Task<IEnumerable<ProductDTO>> GetSortedByName(bool ascending);
    Task UpdateStock(string id, int amount);
    Task<Product> GetEntityById(string id);
    Task UpdateEntity(Product product);
}
