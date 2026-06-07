using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IStockService
{
    Task<IEnumerable<StockDTO>> GetAll();
    Task<IEnumerable<StockDTO>> GetByProductId(string productId);
    Task<StockDTO> Add(StockDTO stockDTO);
    Task<StockDTO> Update(StockDTO stockDTO);
    Task Delete(string id);
}
